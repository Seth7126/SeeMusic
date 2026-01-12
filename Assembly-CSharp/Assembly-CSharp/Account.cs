using System;
using CodeStage.AntiCheat.Detectors;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Parse;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Purchasing;

// Token: 0x02000222 RID: 546
public class Account : MonoBehaviour
{
	// Token: 0x0600657D RID: 25981 RVA: 0x0022763C File Offset: 0x0022583C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240924, XrefRangeEnd = 240936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Task_1_Object_PDM_0(Task<global::Il2CppSystem.Object> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600657E RID: 25982 RVA: 0x00227698 File Offset: 0x00225898
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240936, XrefRangeEnd = 240974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_String_PDM_0(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Public_Void_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x1700130F RID: 4879
	// (get) Token: 0x0600657F RID: 25983 RVA: 0x002276F4 File Offset: 0x002258F4
	// (set) Token: 0x06006583 RID: 25987 RVA: 0x00227858 File Offset: 0x00225A58
	public unsafe static Account prop_Account_0
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240974, XrefRangeEnd = 240976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_get_Instance_Public_Static_get_Account_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Account>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240996, XrefRangeEnd = 241000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Static_set_Void_Account_PDM_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06006580 RID: 25984 RVA: 0x0022773C File Offset: 0x0022593C
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06006581 RID: 25985 RVA: 0x0022778C File Offset: 0x0022598C
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 240981, RefRangeEnd = 240986, XrefRangeStart = 240976, XrefRangeEnd = 240981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator RefreshSubscriptionFromParse(bool param_1 = true, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_RefreshSubscriptionFromParse_Public_IEnumerator_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06006582 RID: 25986 RVA: 0x00227808 File Offset: 0x00225A08
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240986, XrefRangeEnd = 240996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsSubscriptionDevice()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_IsSubscriptionDevice_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06006584 RID: 25988 RVA: 0x002278A4 File Offset: 0x00225AA4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 241030, RefRangeEnd = 241032, XrefRangeStart = 241000, XrefRangeEnd = 241030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateActiveDevicesParse()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_UpdateActiveDevicesParse_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06006585 RID: 25989 RVA: 0x002278E8 File Offset: 0x00225AE8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241032, XrefRangeEnd = 241064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06006586 RID: 25990 RVA: 0x0022792C File Offset: 0x00225B2C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 241246, RefRangeEnd = 241247, XrefRangeStart = 241064, XrefRangeEnd = 241246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ActivateNoUser(DateTime param_1, string param_2, string param_3, bool param_4)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_ActivateNoUser_Public_Void_DateTime_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06006587 RID: 25991 RVA: 0x002279C4 File Offset: 0x00225BC4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06006588 RID: 25992 RVA: 0x00227A08 File Offset: 0x00225C08
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241247, XrefRangeEnd = 241261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06006589 RID: 25993 RVA: 0x00227A4C File Offset: 0x00225C4C
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 241272, RefRangeEnd = 241277, XrefRangeStart = 241261, XrefRangeEnd = 241272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetNameForCurrentDevice()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_GetNameForCurrentDevice_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600658A RID: 25994 RVA: 0x00227A98 File Offset: 0x00225C98
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241277, XrefRangeEnd = 241278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600658B RID: 25995 RVA: 0x00227ADC File Offset: 0x00225CDC
	[CallerCount(0)]
	public unsafe void Method_Private_Void_Task_1_Object_PDM_1(Task<global::Il2CppSystem.Object> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600658C RID: 25996 RVA: 0x00227B38 File Offset: 0x00225D38
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241278, XrefRangeEnd = 241280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600658D RID: 25997 RVA: 0x00227B7C File Offset: 0x00225D7C
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 241285, RefRangeEnd = 241289, XrefRangeStart = 241280, XrefRangeEnd = 241285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator UpdateServerTime()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_UpdateServerTime_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600658E RID: 25998 RVA: 0x00227BD4 File Offset: 0x00225DD4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 241348, RefRangeEnd = 241349, XrefRangeStart = 241289, XrefRangeEnd = 241348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void AddActiveDevice(List<string> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_AddActiveDevice_Public_Void_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600658F RID: 25999 RVA: 0x00227C30 File Offset: 0x00225E30
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241349, XrefRangeEnd = 241354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06006590 RID: 26000 RVA: 0x00227C88 File Offset: 0x00225E88
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 241359, RefRangeEnd = 241361, XrefRangeStart = 241354, XrefRangeEnd = 241359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator ActivateSubscription()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_ActivateSubscription_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06006591 RID: 26001 RVA: 0x00227CE0 File Offset: 0x00225EE0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 241384, RefRangeEnd = 241386, XrefRangeStart = 241361, XrefRangeEnd = 241384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ClearActivationPrefs()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_ClearActivationPrefs_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06006592 RID: 26002 RVA: 0x00227D24 File Offset: 0x00225F24
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241386, XrefRangeEnd = 241419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06006593 RID: 26003 RVA: 0x00227D68 File Offset: 0x00225F68
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241419, XrefRangeEnd = 241424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_Boolean_Boolean_PDM_0(bool param_1 = true, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06006594 RID: 26004 RVA: 0x00227DE4 File Offset: 0x00225FE4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241424, XrefRangeEnd = 241463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Apple(string param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Apple_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06006595 RID: 26005 RVA: 0x00227E40 File Offset: 0x00226040
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 241468, RefRangeEnd = 241469, XrefRangeStart = 241463, XrefRangeEnd = 241468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string Method_Public_String_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Public_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06006596 RID: 26006 RVA: 0x00227E8C File Offset: 0x0022608C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241469, XrefRangeEnd = 241473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06006597 RID: 26007 RVA: 0x00227ED0 File Offset: 0x002260D0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 241491, RefRangeEnd = 241492, XrefRangeStart = 241473, XrefRangeEnd = 241491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06006598 RID: 26008 RVA: 0x00227F14 File Offset: 0x00226114
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 241563, RefRangeEnd = 241565, XrefRangeStart = 241492, XrefRangeEnd = 241563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CheckSubscription(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_CheckSubscription_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06006599 RID: 26009 RVA: 0x00227F68 File Offset: 0x00226168
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241565, XrefRangeEnd = 241577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600659A RID: 26010 RVA: 0x00227FAC File Offset: 0x002261AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241577, XrefRangeEnd = 241601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600659B RID: 26011 RVA: 0x00227FF0 File Offset: 0x002261F0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241601, XrefRangeEnd = 241639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Google(string param_1, string param_2, string param_3)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_3);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Google_Public_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600659C RID: 26012 RVA: 0x0022807C File Offset: 0x0022627C
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 241646, RefRangeEnd = 241654, XrefRangeStart = 241639, XrefRangeEnd = 241646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator LogInUser(string param_1, string param_2, bool param_3 = false, bool param_4 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_LogInUser_Public_IEnumerator_String_String_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600659D RID: 26013 RVA: 0x00228128 File Offset: 0x00226328
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 241684, RefRangeEnd = 241686, XrefRangeStart = 241654, XrefRangeEnd = 241684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateUnreachableTimeLeftText(bool param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_UpdateUnreachableTimeLeftText_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600659E RID: 26014 RVA: 0x0022817C File Offset: 0x0022637C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241686, XrefRangeEnd = 241733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_List_1_String_PDM_0(List<string> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Public_Void_List_1_String_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600659F RID: 26015 RVA: 0x002281D8 File Offset: 0x002263D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065A0 RID: 26016 RVA: 0x0022821C File Offset: 0x0022641C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241733, XrefRangeEnd = 241751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Task_1_Object_PDM_2(Task<global::Il2CppSystem.Object> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060065A1 RID: 26017 RVA: 0x00228278 File Offset: 0x00226478
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 241757, RefRangeEnd = 241762, XrefRangeStart = 241751, XrefRangeEnd = 241757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator DeactivateDevice(string param_1, bool param_2 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_DeactivateDevice_Public_IEnumerator_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060065A2 RID: 26018 RVA: 0x002282F8 File Offset: 0x002264F8
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 241872, RefRangeEnd = 241879, XrefRangeStart = 241762, XrefRangeEnd = 241872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SignOut(bool param_1 = true, bool param_2 = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_SignOut_Public_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065A3 RID: 26019 RVA: 0x00228360 File Offset: 0x00226560
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 241904, RefRangeEnd = 241905, XrefRangeStart = 241879, XrefRangeEnd = 241904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void LoginSuccessful(string param_1, string param_2, bool param_3 = false, Exception param_4 = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_4);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_LoginSuccessful_Public_Void_String_String_Boolean_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065A4 RID: 26020 RVA: 0x002283FC File Offset: 0x002265FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241905, XrefRangeEnd = 241907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065A5 RID: 26021 RVA: 0x00228440 File Offset: 0x00226640
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241907, XrefRangeEnd = 241911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Task_1_Object_PDM_3(Task<global::Il2CppSystem.Object> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060065A6 RID: 26022 RVA: 0x0022849C File Offset: 0x0022669C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 241918, RefRangeEnd = 241919, XrefRangeStart = 241911, XrefRangeEnd = 241918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator CreateAccount(string param_1, string param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_CreateAccount_Public_IEnumerator_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060065A7 RID: 26023 RVA: 0x00228524 File Offset: 0x00226724
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241919, XrefRangeEnd = 241937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Task_1_Object_PDM_4(Task<global::Il2CppSystem.Object> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060065A8 RID: 26024 RVA: 0x00228580 File Offset: 0x00226780
	[CallerCount(0)]
	public unsafe void Method_Private_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065A9 RID: 26025 RVA: 0x002285C4 File Offset: 0x002267C4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 241967, RefRangeEnd = 241968, XrefRangeStart = 241937, XrefRangeEnd = 241967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Boolean_PDM_0(bool param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060065AA RID: 26026 RVA: 0x00228618 File Offset: 0x00226818
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 241968, XrefRangeEnd = 241971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065AB RID: 26027 RVA: 0x0022865C File Offset: 0x0022685C
	[CallerCount(15)]
	[CachedScanResults(RefRangeStart = 242007, RefRangeEnd = 242022, XrefRangeStart = 241971, XrefRangeEnd = 242007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeleteAccount()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_DeleteAccount_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065AC RID: 26028 RVA: 0x002286A0 File Offset: 0x002268A0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 242022, XrefRangeEnd = 242027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator CheckForEmailVerification()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_CheckForEmailVerification_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060065AD RID: 26029 RVA: 0x002286F8 File Offset: 0x002268F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 242027, XrefRangeEnd = 242030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065AE RID: 26030 RVA: 0x0022873C File Offset: 0x0022693C
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 242034, RefRangeEnd = 242040, XrefRangeStart = 242030, XrefRangeEnd = 242034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator CheckMacSubscription()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_CheckMacSubscription_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060065AF RID: 26031 RVA: 0x00228794 File Offset: 0x00226994
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 242045, RefRangeEnd = 242049, XrefRangeStart = 242040, XrefRangeEnd = 242045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator CheckSubscriptionExpiration()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_CheckSubscriptionExpiration_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060065B0 RID: 26032 RVA: 0x002287EC File Offset: 0x002269EC
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060065B1 RID: 26033 RVA: 0x0022883C File Offset: 0x00226A3C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 242124, RefRangeEnd = 242125, XrefRangeStart = 242049, XrefRangeEnd = 242124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Boolean_PDM_1(bool param_1 = false)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060065B2 RID: 26034 RVA: 0x00228890 File Offset: 0x00226A90
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 242195, RefRangeEnd = 242196, XrefRangeStart = 242125, XrefRangeEnd = 242195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void TooManyDevicesAlert(bool param_1 = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_TooManyDevicesAlert_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060065B3 RID: 26035 RVA: 0x002288E4 File Offset: 0x00226AE4
	[CallerCount(16)]
	[CachedScanResults(RefRangeStart = 242199, RefRangeEnd = 242215, XrefRangeStart = 242196, XrefRangeEnd = 242199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PurchaseComplete(Product param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_PurchaseComplete_Public_Void_Product_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060065B4 RID: 26036 RVA: 0x00228940 File Offset: 0x00226B40
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 242215, XrefRangeEnd = 242233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Task_1_Object_PDM_5(Task<global::Il2CppSystem.Object> param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060065B5 RID: 26037 RVA: 0x0022899C File Offset: 0x00226B9C
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 242242, RefRangeEnd = 242250, XrefRangeStart = 242233, XrefRangeEnd = 242242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator PurchaseComplete(string param_1, string param_2 = "", Product param_3 = null, string param_4 = "")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(param_1);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_2);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_3);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(param_4);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_PurchaseComplete_Public_IEnumerator_String_String_Product_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060065B6 RID: 26038 RVA: 0x00228A54 File Offset: 0x00226C54
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 242344, RefRangeEnd = 242347, XrefRangeStart = 242250, XrefRangeEnd = 242344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CheckDeviceCount()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_CheckDeviceCount_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065B7 RID: 26039 RVA: 0x00228A98 File Offset: 0x00226C98
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 242347, XrefRangeEnd = 242397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Account()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065B8 RID: 26040 RVA: 0x00228AE4 File Offset: 0x00226CE4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 242430, RefRangeEnd = 242432, XrefRangeStart = 242397, XrefRangeEnd = 242430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStringArray GetInfoForDevice(int param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_GetInfoForDevice_Public_Il2CppStringArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}
	}

	// Token: 0x060065B9 RID: 26041 RVA: 0x00228B4C File Offset: 0x00226D4C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 242444, RefRangeEnd = 242446, XrefRangeStart = 242432, XrefRangeEnd = 242444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SubscriptionActivatedAlert()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_SubscriptionActivatedAlert_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065BA RID: 26042 RVA: 0x00228B90 File Offset: 0x00226D90
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 242464, RefRangeEnd = 242465, XrefRangeStart = 242446, XrefRangeEnd = 242464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateUnreachableTime()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_UpdateUnreachableTime_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065BB RID: 26043 RVA: 0x00228BD4 File Offset: 0x00226DD4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065BC RID: 26044 RVA: 0x00228C18 File Offset: 0x00226E18
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 242489, RefRangeEnd = 242496, XrefRangeStart = 242465, XrefRangeEnd = 242489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void DeactivateDeviceButtonAction()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_DeactivateDeviceButtonAction_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065BD RID: 26045 RVA: 0x00228C5C File Offset: 0x00226E5C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 242496, XrefRangeEnd = 242568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Boolean_PDM_2(bool param_1 = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060065BE RID: 26046 RVA: 0x00228CB0 File Offset: 0x00226EB0
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 242570, RefRangeEnd = 242582, XrefRangeStart = 242568, XrefRangeEnd = 242570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool IsApplePlatform()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_IsApplePlatform_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060065BF RID: 26047 RVA: 0x00228D00 File Offset: 0x00226F00
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_14()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065C0 RID: 26048 RVA: 0x00228D44 File Offset: 0x00226F44
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 242648, RefRangeEnd = 242653, XrefRangeStart = 242582, XrefRangeEnd = 242648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateActiveDevices()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_UpdateActiveDevices_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065C1 RID: 26049 RVA: 0x00228D88 File Offset: 0x00226F88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 242653, XrefRangeEnd = 242658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Public_IEnumerator_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060065C2 RID: 26050 RVA: 0x00228DE0 File Offset: 0x00226FE0
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065C3 RID: 26051 RVA: 0x00228E24 File Offset: 0x00227024
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060065C4 RID: 26052 RVA: 0x00228E74 File Offset: 0x00227074
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 242658, XrefRangeEnd = 242665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool Method_Public_Boolean_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Public_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060065C5 RID: 26053 RVA: 0x00228EC4 File Offset: 0x002270C4
	[CallerCount(0)]
	public unsafe bool Method_Private_Boolean_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Boolean_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060065C6 RID: 26054 RVA: 0x00228F14 File Offset: 0x00227114
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 242665, XrefRangeEnd = 242683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065C7 RID: 26055 RVA: 0x00228F58 File Offset: 0x00227158
	[CallerCount(16)]
	[CachedScanResults(RefRangeStart = 242199, RefRangeEnd = 242215, XrefRangeStart = 242199, XrefRangeEnd = 242215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Product_0(Product param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Public_Void_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060065C8 RID: 26056 RVA: 0x00228FB4 File Offset: 0x002271B4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 242683, XrefRangeEnd = 242697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_15()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065C9 RID: 26057 RVA: 0x00228FF8 File Offset: 0x002271F8
	[CallerCount(0)]
	public unsafe void Method_Private_Void_PDM_16()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065CA RID: 26058 RVA: 0x0022903C File Offset: 0x0022723C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 242697, XrefRangeEnd = 242699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_17()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_Method_Private_Void_PDM_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060065CB RID: 26059 RVA: 0x00229080 File Offset: 0x00227280
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 242704, RefRangeEnd = 242706, XrefRangeStart = 242699, XrefRangeEnd = 242704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetDeviceIdentifierFromModalScroller()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_GetDeviceIdentifierFromModalScroller_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x060065CC RID: 26060 RVA: 0x002290CC File Offset: 0x002272CC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 242711, RefRangeEnd = 242712, XrefRangeStart = 242706, XrefRangeEnd = 242711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator UpdateServerTimeWithInternetCheck()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.NativeMethodInfoPtr_UpdateServerTimeWithInternetCheck_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x060065CD RID: 26061 RVA: 0x00229124 File Offset: 0x00227324
	// Note: this type is marked as 'beforefieldinit'.
	static Account()
	{
		Il2CppClassPointerStore<Account>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "Account");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account>.NativeClassPtr);
		Account.NativeFieldInfoPtr_field_Private_Static_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "JOHCOGCAEAK");
		Account.NativeFieldInfoPtr_field_Private_Static_Account_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "<HOLNFGBMPDC>k__BackingField");
		Account.NativeFieldInfoPtr_SceneSingleton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "SceneSingleton");
		Account.NativeFieldInfoPtr_MIDIControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "MIDIControl");
		Account.NativeFieldInfoPtr_UIManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "UIManager");
		Account.NativeFieldInfoPtr_NoteAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "NoteAnimation");
		Account.NativeFieldInfoPtr_KeyboardAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "KeyboardAnimation");
		Account.NativeFieldInfoPtr_ParticleAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "ParticleAnimation");
		Account.NativeFieldInfoPtr_Preferences = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "Preferences");
		Account.NativeFieldInfoPtr_email = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "email");
		Account.NativeFieldInfoPtr_password = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "password");
		Account.NativeFieldInfoPtr_userID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "userID");
		Account.NativeFieldInfoPtr_parseUser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "parseUser");
		Account.NativeFieldInfoPtr_AppleUserID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "AppleUserID");
		Account.NativeFieldInfoPtr_AppleUserEmail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "AppleUserEmail");
		Account.NativeFieldInfoPtr_AppleUserFullName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "AppleUserFullName");
		Account.NativeFieldInfoPtr_AppleUserObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "AppleUserObject");
		Account.NativeFieldInfoPtr_LoggedInApple = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "LoggedInApple");
		Account.NativeFieldInfoPtr_LoginAppleFailed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "LoginAppleFailed");
		Account.NativeFieldInfoPtr_LoggedInAccount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "LoggedInAccount");
		Account.NativeFieldInfoPtr_loginFailed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "loginFailed");
		Account.NativeFieldInfoPtr_emailVerified = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "emailVerified");
		Account.NativeFieldInfoPtr_subscriptionActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "subscriptionActive");
		Account.NativeFieldInfoPtr_noRestorePurchasesAlert = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "noRestorePurchasesAlert");
		Account.NativeFieldInfoPtr_subscriptionNeedsRenewal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "subscriptionNeedsRenewal");
		Account.NativeFieldInfoPtr_subscriptionType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "subscriptionType");
		Account.NativeFieldInfoPtr_subscriptionDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "subscriptionDevice");
		Account.NativeFieldInfoPtr_subscriptionExpiration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "subscriptionExpiration");
		Account.NativeFieldInfoPtr_subscriptionTransactionID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "subscriptionTransactionID");
		Account.NativeFieldInfoPtr_subscriptionPurchaseDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "subscriptionPurchaseDate");
		Account.NativeFieldInfoPtr_maxDevicesAllowed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "maxDevicesAllowed");
		Account.NativeFieldInfoPtr_appUnlocked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "appUnlocked");
		Account.NativeFieldInfoPtr_PabblyURL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "PabblyURL");
		Account.NativeFieldInfoPtr_PabblyURLExpiration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "PabblyURLExpiration");
		Account.NativeFieldInfoPtr_PabblyCustomerID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "PabblyCustomerID");
		Account.NativeFieldInfoPtr_PabblyPlanID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "PabblyPlanID");
		Account.NativeFieldInfoPtr_PabblyProductID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "PabblyProductID");
		Account.NativeFieldInfoPtr_PurchaseDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "PurchaseDate");
		Account.NativeFieldInfoPtr_UseSignInWithApple = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "UseSignInWithApple");
		Account.NativeFieldInfoPtr_SignedInWithApple = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "SignedInWithApple");
		Account.NativeFieldInfoPtr_date = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "date");
		Account.NativeFieldInfoPtr_expirationDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "expirationDate");
		Account.NativeFieldInfoPtr_dateCheckWorked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "dateCheckWorked");
		Account.NativeFieldInfoPtr_dateCheckOn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "dateCheckOn");
		Account.NativeFieldInfoPtr_InstallDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "InstallDate");
		Account.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "CGBGOJAMABJ");
		Account.NativeFieldInfoPtr_unsuccessfulLogins = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "unsuccessfulLogins");
		Account.NativeFieldInfoPtr_unsuccessfulLoginAlertShown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "unsuccessfulLoginAlertShown");
		Account.NativeFieldInfoPtr_automatedLoginFailed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "automatedLoginFailed");
		Account.NativeFieldInfoPtr_loggingInUser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "loggingInUser");
		Account.NativeFieldInfoPtr_refreshingSubscription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "refreshingSubscription");
		Account.NativeFieldInfoPtr_checkingSubscriptionExpiration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "checkingSubscriptionExpiration");
		Account.NativeFieldInfoPtr_lastRefreshSubscriptionFromParse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "lastRefreshSubscriptionFromParse");
		Account.NativeFieldInfoPtr_lastExpirationCheck = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "lastExpirationCheck");
		Account.NativeFieldInfoPtr_lastEmailVerificationCheck = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "lastEmailVerificationCheck");
		Account.NativeFieldInfoPtr_lastWatermarkCheck = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "lastWatermarkCheck");
		Account.NativeFieldInfoPtr_lastLoginAttempt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "lastLoginAttempt");
		Account.NativeFieldInfoPtr_lastMonthlyRestoreAttempt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "lastMonthlyRestoreAttempt");
		Account.NativeFieldInfoPtr_ActivatingSubscription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "ActivatingSubscription");
		Account.NativeFieldInfoPtr_updatingServerTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "updatingServerTime");
		Account.NativeFieldInfoPtr_serverTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "serverTime");
		Account.NativeFieldInfoPtr_hasServerTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "hasServerTime");
		Account.NativeFieldInfoPtr_openingUpgradeWindow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "openingUpgradeWindow");
		Account.NativeFieldInfoPtr_timeCheatingDetector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "timeCheatingDetector");
		Account.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "DBPPPLKNJBD");
		Account.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "BHGEFHMAGHL");
		Account.NativeFieldInfoPtr_verifySubscriptionComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "verifySubscriptionComplete");
		Account.NativeFieldInfoPtr_parseInfoUpToDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "parseInfoUpToDate");
		Account.NativeFieldInfoPtr_activeDevicesList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "activeDevicesList");
		Account.NativeFieldInfoPtr_activeDevices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "activeDevices");
		Account.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "MHFNMGFPHIL");
		Account.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "NKAFPBFLDOK");
		Account.NativeFieldInfoPtr_purchaseCompleting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "purchaseCompleting");
		Account.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "MCLEINOAMFI");
		Account.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "FOLMCEPMCPE");
		Account.NativeFieldInfoPtr_field_Private_Boolean_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account>.NativeClassPtr, "EOJCJNDENHE");
		Account.NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680079);
		Account.NativeMethodInfoPtr_Method_Public_Void_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680080);
		Account.NativeMethodInfoPtr_get_Instance_Public_Static_get_Account_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680081);
		Account.NativeMethodInfoPtr_Method_Private_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680082);
		Account.NativeMethodInfoPtr_RefreshSubscriptionFromParse_Public_IEnumerator_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680083);
		Account.NativeMethodInfoPtr_IsSubscriptionDevice_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680084);
		Account.NativeMethodInfoPtr_Method_Private_Static_set_Void_Account_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680085);
		Account.NativeMethodInfoPtr_UpdateActiveDevicesParse_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680086);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680087);
		Account.NativeMethodInfoPtr_ActivateNoUser_Public_Void_DateTime_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680088);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680089);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680090);
		Account.NativeMethodInfoPtr_GetNameForCurrentDevice_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680091);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680092);
		Account.NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680093);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680094);
		Account.NativeMethodInfoPtr_UpdateServerTime_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680095);
		Account.NativeMethodInfoPtr_AddActiveDevice_Public_Void_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680096);
		Account.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680097);
		Account.NativeMethodInfoPtr_ActivateSubscription_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680098);
		Account.NativeMethodInfoPtr_ClearActivationPrefs_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680099);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680100);
		Account.NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680101);
		Account.NativeMethodInfoPtr_Apple_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680102);
		Account.NativeMethodInfoPtr_Method_Public_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680103);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680104);
		Account.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680105);
		Account.NativeMethodInfoPtr_CheckSubscription_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680106);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680107);
		Account.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680108);
		Account.NativeMethodInfoPtr_Google_Public_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680109);
		Account.NativeMethodInfoPtr_LogInUser_Public_IEnumerator_String_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680110);
		Account.NativeMethodInfoPtr_UpdateUnreachableTimeLeftText_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680111);
		Account.NativeMethodInfoPtr_Method_Public_Void_List_1_String_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680112);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680113);
		Account.NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680114);
		Account.NativeMethodInfoPtr_DeactivateDevice_Public_IEnumerator_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680115);
		Account.NativeMethodInfoPtr_SignOut_Public_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680116);
		Account.NativeMethodInfoPtr_LoginSuccessful_Public_Void_String_String_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680117);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680118);
		Account.NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680119);
		Account.NativeMethodInfoPtr_CreateAccount_Public_IEnumerator_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680120);
		Account.NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680121);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680122);
		Account.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680123);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680124);
		Account.NativeMethodInfoPtr_DeleteAccount_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680125);
		Account.NativeMethodInfoPtr_CheckForEmailVerification_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680126);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680127);
		Account.NativeMethodInfoPtr_CheckMacSubscription_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680128);
		Account.NativeMethodInfoPtr_CheckSubscriptionExpiration_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680129);
		Account.NativeMethodInfoPtr_Method_Private_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680130);
		Account.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680131);
		Account.NativeMethodInfoPtr_TooManyDevicesAlert_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680132);
		Account.NativeMethodInfoPtr_PurchaseComplete_Public_Void_Product_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680133);
		Account.NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680134);
		Account.NativeMethodInfoPtr_PurchaseComplete_Public_IEnumerator_String_String_Product_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680135);
		Account.NativeMethodInfoPtr_CheckDeviceCount_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680136);
		Account.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680137);
		Account.NativeMethodInfoPtr_GetInfoForDevice_Public_Il2CppStringArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680138);
		Account.NativeMethodInfoPtr_SubscriptionActivatedAlert_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680139);
		Account.NativeMethodInfoPtr_UpdateUnreachableTime_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680140);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680141);
		Account.NativeMethodInfoPtr_DeactivateDeviceButtonAction_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680142);
		Account.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680143);
		Account.NativeMethodInfoPtr_IsApplePlatform_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680144);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680145);
		Account.NativeMethodInfoPtr_UpdateActiveDevices_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680146);
		Account.NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680147);
		Account.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680148);
		Account.NativeMethodInfoPtr_Method_Private_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680149);
		Account.NativeMethodInfoPtr_Method_Public_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680150);
		Account.NativeMethodInfoPtr_Method_Private_Boolean_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680151);
		Account.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680152);
		Account.NativeMethodInfoPtr_Method_Public_Void_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680153);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680154);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680155);
		Account.NativeMethodInfoPtr_Method_Private_Void_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680156);
		Account.NativeMethodInfoPtr_GetDeviceIdentifierFromModalScroller_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680157);
		Account.NativeMethodInfoPtr_UpdateServerTimeWithInternetCheck_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account>.NativeClassPtr, 100680158);
	}

	// Token: 0x060065CE RID: 26062 RVA: 0x000057FC File Offset: 0x000039FC
	public Account(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170012C3 RID: 4803
	// (get) Token: 0x060065CF RID: 26063 RVA: 0x00229D84 File Offset: 0x00227F84
	// (set) Token: 0x060065D0 RID: 26064 RVA: 0x00229DAF File Offset: 0x00227FAF
	public unsafe static Account field_Private_Static_Account_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(Account.NativeFieldInfoPtr_field_Private_Static_Account_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(Account.NativeFieldInfoPtr_field_Private_Static_Account_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170012C4 RID: 4804
	// (get) Token: 0x060065D1 RID: 26065 RVA: 0x00229DC4 File Offset: 0x00227FC4
	// (set) Token: 0x060065D2 RID: 26066 RVA: 0x00229DEF File Offset: 0x00227FEF
	public unsafe static Account field_Private_Static_Account_1
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(Account.NativeFieldInfoPtr_field_Private_Static_Account_1, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(Account.NativeFieldInfoPtr_field_Private_Static_Account_1, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170012C5 RID: 4805
	// (get) Token: 0x060065D3 RID: 26067 RVA: 0x00229E04 File Offset: 0x00228004
	// (set) Token: 0x060065D4 RID: 26068 RVA: 0x00229E38 File Offset: 0x00228038
	public unsafe SceneSingleton SceneSingleton
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_SceneSingleton);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneSingleton>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_SceneSingleton), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170012C6 RID: 4806
	// (get) Token: 0x060065D5 RID: 26069 RVA: 0x00229E60 File Offset: 0x00228060
	// (set) Token: 0x060065D6 RID: 26070 RVA: 0x00229E94 File Offset: 0x00228094
	public unsafe MIDIControl MIDIControl
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_MIDIControl);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDIControl>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_MIDIControl), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170012C7 RID: 4807
	// (get) Token: 0x060065D7 RID: 26071 RVA: 0x00229EBC File Offset: 0x002280BC
	// (set) Token: 0x060065D8 RID: 26072 RVA: 0x00229EF0 File Offset: 0x002280F0
	public unsafe UIManager UIManager
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_UIManager);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIManager>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_UIManager), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170012C8 RID: 4808
	// (get) Token: 0x060065D9 RID: 26073 RVA: 0x00229F18 File Offset: 0x00228118
	// (set) Token: 0x060065DA RID: 26074 RVA: 0x00229F4C File Offset: 0x0022814C
	public unsafe NoteAnimation NoteAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_NoteAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_NoteAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170012C9 RID: 4809
	// (get) Token: 0x060065DB RID: 26075 RVA: 0x00229F74 File Offset: 0x00228174
	// (set) Token: 0x060065DC RID: 26076 RVA: 0x00229FA8 File Offset: 0x002281A8
	public unsafe KeyboardAnimation KeyboardAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_KeyboardAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<KeyboardAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_KeyboardAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170012CA RID: 4810
	// (get) Token: 0x060065DD RID: 26077 RVA: 0x00229FD0 File Offset: 0x002281D0
	// (set) Token: 0x060065DE RID: 26078 RVA: 0x0022A004 File Offset: 0x00228204
	public unsafe ParticleAnimation ParticleAnimation
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_ParticleAnimation);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParticleAnimation>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_ParticleAnimation), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170012CB RID: 4811
	// (get) Token: 0x060065DF RID: 26079 RVA: 0x0022A02C File Offset: 0x0022822C
	// (set) Token: 0x060065E0 RID: 26080 RVA: 0x0022A060 File Offset: 0x00228260
	public unsafe Preferences Preferences
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_Preferences);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Preferences>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_Preferences), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170012CC RID: 4812
	// (get) Token: 0x060065E1 RID: 26081 RVA: 0x0022A088 File Offset: 0x00228288
	// (set) Token: 0x060065E2 RID: 26082 RVA: 0x0022A0B1 File Offset: 0x002282B1
	public unsafe string email
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_email);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_email), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170012CD RID: 4813
	// (get) Token: 0x060065E3 RID: 26083 RVA: 0x0022A0D8 File Offset: 0x002282D8
	// (set) Token: 0x060065E4 RID: 26084 RVA: 0x0022A101 File Offset: 0x00228301
	public unsafe string password
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_password);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_password), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170012CE RID: 4814
	// (get) Token: 0x060065E5 RID: 26085 RVA: 0x0022A128 File Offset: 0x00228328
	// (set) Token: 0x060065E6 RID: 26086 RVA: 0x0022A151 File Offset: 0x00228351
	public unsafe string userID
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_userID);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_userID), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170012CF RID: 4815
	// (get) Token: 0x060065E7 RID: 26087 RVA: 0x0022A178 File Offset: 0x00228378
	// (set) Token: 0x060065E8 RID: 26088 RVA: 0x0022A1AC File Offset: 0x002283AC
	public unsafe ParseUser parseUser
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_parseUser);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_parseUser), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170012D0 RID: 4816
	// (get) Token: 0x060065E9 RID: 26089 RVA: 0x0022A1D4 File Offset: 0x002283D4
	// (set) Token: 0x060065EA RID: 26090 RVA: 0x0022A1FD File Offset: 0x002283FD
	public unsafe string AppleUserID
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_AppleUserID);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_AppleUserID), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170012D1 RID: 4817
	// (get) Token: 0x060065EB RID: 26091 RVA: 0x0022A224 File Offset: 0x00228424
	// (set) Token: 0x060065EC RID: 26092 RVA: 0x0022A24D File Offset: 0x0022844D
	public unsafe string AppleUserEmail
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_AppleUserEmail);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_AppleUserEmail), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170012D2 RID: 4818
	// (get) Token: 0x060065ED RID: 26093 RVA: 0x0022A274 File Offset: 0x00228474
	// (set) Token: 0x060065EE RID: 26094 RVA: 0x0022A29D File Offset: 0x0022849D
	public unsafe string AppleUserFullName
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_AppleUserFullName);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_AppleUserFullName), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170012D3 RID: 4819
	// (get) Token: 0x060065EF RID: 26095 RVA: 0x0022A2C4 File Offset: 0x002284C4
	// (set) Token: 0x060065F0 RID: 26096 RVA: 0x0022A2F8 File Offset: 0x002284F8
	public unsafe ParseObject AppleUserObject
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_AppleUserObject);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_AppleUserObject), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170012D4 RID: 4820
	// (get) Token: 0x060065F1 RID: 26097 RVA: 0x0022A320 File Offset: 0x00228520
	// (set) Token: 0x060065F2 RID: 26098 RVA: 0x0022A348 File Offset: 0x00228548
	public unsafe bool LoggedInApple
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_LoggedInApple);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_LoggedInApple)) = value;
		}
	}

	// Token: 0x170012D5 RID: 4821
	// (get) Token: 0x060065F3 RID: 26099 RVA: 0x0022A36C File Offset: 0x0022856C
	// (set) Token: 0x060065F4 RID: 26100 RVA: 0x0022A394 File Offset: 0x00228594
	public unsafe bool LoginAppleFailed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_LoginAppleFailed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_LoginAppleFailed)) = value;
		}
	}

	// Token: 0x170012D6 RID: 4822
	// (get) Token: 0x060065F5 RID: 26101 RVA: 0x0022A3B8 File Offset: 0x002285B8
	// (set) Token: 0x060065F6 RID: 26102 RVA: 0x0022A3E0 File Offset: 0x002285E0
	public unsafe bool LoggedInAccount
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_LoggedInAccount);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_LoggedInAccount)) = value;
		}
	}

	// Token: 0x170012D7 RID: 4823
	// (get) Token: 0x060065F7 RID: 26103 RVA: 0x0022A404 File Offset: 0x00228604
	// (set) Token: 0x060065F8 RID: 26104 RVA: 0x0022A42C File Offset: 0x0022862C
	public unsafe bool loginFailed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_loginFailed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_loginFailed)) = value;
		}
	}

	// Token: 0x170012D8 RID: 4824
	// (get) Token: 0x060065F9 RID: 26105 RVA: 0x0022A450 File Offset: 0x00228650
	// (set) Token: 0x060065FA RID: 26106 RVA: 0x0022A478 File Offset: 0x00228678
	public unsafe bool emailVerified
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_emailVerified);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_emailVerified)) = value;
		}
	}

	// Token: 0x170012D9 RID: 4825
	// (get) Token: 0x060065FB RID: 26107 RVA: 0x0022A49C File Offset: 0x0022869C
	// (set) Token: 0x060065FC RID: 26108 RVA: 0x0022A4C4 File Offset: 0x002286C4
	public unsafe bool subscriptionActive
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_subscriptionActive);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_subscriptionActive)) = value;
		}
	}

	// Token: 0x170012DA RID: 4826
	// (get) Token: 0x060065FD RID: 26109 RVA: 0x0022A4E8 File Offset: 0x002286E8
	// (set) Token: 0x060065FE RID: 26110 RVA: 0x0022A510 File Offset: 0x00228710
	public unsafe bool noRestorePurchasesAlert
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_noRestorePurchasesAlert);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_noRestorePurchasesAlert)) = value;
		}
	}

	// Token: 0x170012DB RID: 4827
	// (get) Token: 0x060065FF RID: 26111 RVA: 0x0022A534 File Offset: 0x00228734
	// (set) Token: 0x06006600 RID: 26112 RVA: 0x0022A55C File Offset: 0x0022875C
	public unsafe bool subscriptionNeedsRenewal
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_subscriptionNeedsRenewal);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_subscriptionNeedsRenewal)) = value;
		}
	}

	// Token: 0x170012DC RID: 4828
	// (get) Token: 0x06006601 RID: 26113 RVA: 0x0022A580 File Offset: 0x00228780
	// (set) Token: 0x06006602 RID: 26114 RVA: 0x0022A5A9 File Offset: 0x002287A9
	public unsafe string subscriptionType
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_subscriptionType);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_subscriptionType), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170012DD RID: 4829
	// (get) Token: 0x06006603 RID: 26115 RVA: 0x0022A5D0 File Offset: 0x002287D0
	// (set) Token: 0x06006604 RID: 26116 RVA: 0x0022A5F9 File Offset: 0x002287F9
	public unsafe string subscriptionDevice
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_subscriptionDevice);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_subscriptionDevice), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170012DE RID: 4830
	// (get) Token: 0x06006605 RID: 26117 RVA: 0x0022A620 File Offset: 0x00228820
	// (set) Token: 0x06006606 RID: 26118 RVA: 0x0022A648 File Offset: 0x00228848
	public unsafe DateTime subscriptionExpiration
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_subscriptionExpiration);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_subscriptionExpiration)) = value;
		}
	}

	// Token: 0x170012DF RID: 4831
	// (get) Token: 0x06006607 RID: 26119 RVA: 0x0022A66C File Offset: 0x0022886C
	// (set) Token: 0x06006608 RID: 26120 RVA: 0x0022A695 File Offset: 0x00228895
	public unsafe string subscriptionTransactionID
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_subscriptionTransactionID);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_subscriptionTransactionID), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170012E0 RID: 4832
	// (get) Token: 0x06006609 RID: 26121 RVA: 0x0022A6BC File Offset: 0x002288BC
	// (set) Token: 0x0600660A RID: 26122 RVA: 0x0022A6E4 File Offset: 0x002288E4
	public unsafe DateTime subscriptionPurchaseDate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_subscriptionPurchaseDate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_subscriptionPurchaseDate)) = value;
		}
	}

	// Token: 0x170012E1 RID: 4833
	// (get) Token: 0x0600660B RID: 26123 RVA: 0x0022A708 File Offset: 0x00228908
	// (set) Token: 0x0600660C RID: 26124 RVA: 0x0022A730 File Offset: 0x00228930
	public unsafe int maxDevicesAllowed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_maxDevicesAllowed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_maxDevicesAllowed)) = value;
		}
	}

	// Token: 0x170012E2 RID: 4834
	// (get) Token: 0x0600660D RID: 26125 RVA: 0x0022A754 File Offset: 0x00228954
	// (set) Token: 0x0600660E RID: 26126 RVA: 0x0022A77C File Offset: 0x0022897C
	public unsafe bool appUnlocked
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_appUnlocked);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_appUnlocked)) = value;
		}
	}

	// Token: 0x170012E3 RID: 4835
	// (get) Token: 0x0600660F RID: 26127 RVA: 0x0022A7A0 File Offset: 0x002289A0
	// (set) Token: 0x06006610 RID: 26128 RVA: 0x0022A7C9 File Offset: 0x002289C9
	public unsafe string PabblyURL
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_PabblyURL);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_PabblyURL), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170012E4 RID: 4836
	// (get) Token: 0x06006611 RID: 26129 RVA: 0x0022A7F0 File Offset: 0x002289F0
	// (set) Token: 0x06006612 RID: 26130 RVA: 0x0022A818 File Offset: 0x00228A18
	public unsafe DateTime PabblyURLExpiration
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_PabblyURLExpiration);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_PabblyURLExpiration)) = value;
		}
	}

	// Token: 0x170012E5 RID: 4837
	// (get) Token: 0x06006613 RID: 26131 RVA: 0x0022A83C File Offset: 0x00228A3C
	// (set) Token: 0x06006614 RID: 26132 RVA: 0x0022A865 File Offset: 0x00228A65
	public unsafe string PabblyCustomerID
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_PabblyCustomerID);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_PabblyCustomerID), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170012E6 RID: 4838
	// (get) Token: 0x06006615 RID: 26133 RVA: 0x0022A88C File Offset: 0x00228A8C
	// (set) Token: 0x06006616 RID: 26134 RVA: 0x0022A8B5 File Offset: 0x00228AB5
	public unsafe string PabblyPlanID
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_PabblyPlanID);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_PabblyPlanID), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170012E7 RID: 4839
	// (get) Token: 0x06006617 RID: 26135 RVA: 0x0022A8DC File Offset: 0x00228ADC
	// (set) Token: 0x06006618 RID: 26136 RVA: 0x0022A905 File Offset: 0x00228B05
	public unsafe string PabblyProductID
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_PabblyProductID);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_PabblyProductID), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170012E8 RID: 4840
	// (get) Token: 0x06006619 RID: 26137 RVA: 0x0022A92C File Offset: 0x00228B2C
	// (set) Token: 0x0600661A RID: 26138 RVA: 0x0022A954 File Offset: 0x00228B54
	public unsafe DateTime PurchaseDate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_PurchaseDate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_PurchaseDate)) = value;
		}
	}

	// Token: 0x170012E9 RID: 4841
	// (get) Token: 0x0600661B RID: 26139 RVA: 0x0022A978 File Offset: 0x00228B78
	// (set) Token: 0x0600661C RID: 26140 RVA: 0x0022A9A0 File Offset: 0x00228BA0
	public unsafe bool UseSignInWithApple
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_UseSignInWithApple);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_UseSignInWithApple)) = value;
		}
	}

	// Token: 0x170012EA RID: 4842
	// (get) Token: 0x0600661D RID: 26141 RVA: 0x0022A9C4 File Offset: 0x00228BC4
	// (set) Token: 0x0600661E RID: 26142 RVA: 0x0022A9EC File Offset: 0x00228BEC
	public unsafe bool SignedInWithApple
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_SignedInWithApple);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_SignedInWithApple)) = value;
		}
	}

	// Token: 0x170012EB RID: 4843
	// (get) Token: 0x0600661F RID: 26143 RVA: 0x0022AA10 File Offset: 0x00228C10
	// (set) Token: 0x06006620 RID: 26144 RVA: 0x0022AA38 File Offset: 0x00228C38
	public unsafe DateTime date
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_date);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_date)) = value;
		}
	}

	// Token: 0x170012EC RID: 4844
	// (get) Token: 0x06006621 RID: 26145 RVA: 0x0022AA5C File Offset: 0x00228C5C
	// (set) Token: 0x06006622 RID: 26146 RVA: 0x0022AA84 File Offset: 0x00228C84
	public unsafe DateTime expirationDate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_expirationDate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_expirationDate)) = value;
		}
	}

	// Token: 0x170012ED RID: 4845
	// (get) Token: 0x06006623 RID: 26147 RVA: 0x0022AAA8 File Offset: 0x00228CA8
	// (set) Token: 0x06006624 RID: 26148 RVA: 0x0022AAD0 File Offset: 0x00228CD0
	public unsafe bool dateCheckWorked
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_dateCheckWorked);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_dateCheckWorked)) = value;
		}
	}

	// Token: 0x170012EE RID: 4846
	// (get) Token: 0x06006625 RID: 26149 RVA: 0x0022AAF4 File Offset: 0x00228CF4
	// (set) Token: 0x06006626 RID: 26150 RVA: 0x0022AB1C File Offset: 0x00228D1C
	public unsafe bool dateCheckOn
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_dateCheckOn);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_dateCheckOn)) = value;
		}
	}

	// Token: 0x170012EF RID: 4847
	// (get) Token: 0x06006627 RID: 26151 RVA: 0x0022AB40 File Offset: 0x00228D40
	// (set) Token: 0x06006628 RID: 26152 RVA: 0x0022AB68 File Offset: 0x00228D68
	public unsafe DateTime InstallDate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_InstallDate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_InstallDate)) = value;
		}
	}

	// Token: 0x170012F0 RID: 4848
	// (get) Token: 0x06006629 RID: 26153 RVA: 0x0022AB8C File Offset: 0x00228D8C
	// (set) Token: 0x0600662A RID: 26154 RVA: 0x0022ABB4 File Offset: 0x00228DB4
	public unsafe bool field_Private_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Boolean_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
		}
	}

	// Token: 0x170012F1 RID: 4849
	// (get) Token: 0x0600662B RID: 26155 RVA: 0x0022ABD8 File Offset: 0x00228DD8
	// (set) Token: 0x0600662C RID: 26156 RVA: 0x0022AC00 File Offset: 0x00228E00
	public unsafe int unsuccessfulLogins
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_unsuccessfulLogins);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_unsuccessfulLogins)) = value;
		}
	}

	// Token: 0x170012F2 RID: 4850
	// (get) Token: 0x0600662D RID: 26157 RVA: 0x0022AC24 File Offset: 0x00228E24
	// (set) Token: 0x0600662E RID: 26158 RVA: 0x0022AC4C File Offset: 0x00228E4C
	public unsafe bool unsuccessfulLoginAlertShown
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_unsuccessfulLoginAlertShown);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_unsuccessfulLoginAlertShown)) = value;
		}
	}

	// Token: 0x170012F3 RID: 4851
	// (get) Token: 0x0600662F RID: 26159 RVA: 0x0022AC70 File Offset: 0x00228E70
	// (set) Token: 0x06006630 RID: 26160 RVA: 0x0022AC98 File Offset: 0x00228E98
	public unsafe bool automatedLoginFailed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_automatedLoginFailed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_automatedLoginFailed)) = value;
		}
	}

	// Token: 0x170012F4 RID: 4852
	// (get) Token: 0x06006631 RID: 26161 RVA: 0x0022ACBC File Offset: 0x00228EBC
	// (set) Token: 0x06006632 RID: 26162 RVA: 0x0022ACE4 File Offset: 0x00228EE4
	public unsafe bool loggingInUser
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_loggingInUser);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_loggingInUser)) = value;
		}
	}

	// Token: 0x170012F5 RID: 4853
	// (get) Token: 0x06006633 RID: 26163 RVA: 0x0022AD08 File Offset: 0x00228F08
	// (set) Token: 0x06006634 RID: 26164 RVA: 0x0022AD30 File Offset: 0x00228F30
	public unsafe bool refreshingSubscription
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_refreshingSubscription);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_refreshingSubscription)) = value;
		}
	}

	// Token: 0x170012F6 RID: 4854
	// (get) Token: 0x06006635 RID: 26165 RVA: 0x0022AD54 File Offset: 0x00228F54
	// (set) Token: 0x06006636 RID: 26166 RVA: 0x0022AD7C File Offset: 0x00228F7C
	public unsafe bool checkingSubscriptionExpiration
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_checkingSubscriptionExpiration);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_checkingSubscriptionExpiration)) = value;
		}
	}

	// Token: 0x170012F7 RID: 4855
	// (get) Token: 0x06006637 RID: 26167 RVA: 0x0022ADA0 File Offset: 0x00228FA0
	// (set) Token: 0x06006638 RID: 26168 RVA: 0x0022ADC8 File Offset: 0x00228FC8
	public unsafe float lastRefreshSubscriptionFromParse
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_lastRefreshSubscriptionFromParse);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_lastRefreshSubscriptionFromParse)) = value;
		}
	}

	// Token: 0x170012F8 RID: 4856
	// (get) Token: 0x06006639 RID: 26169 RVA: 0x0022ADEC File Offset: 0x00228FEC
	// (set) Token: 0x0600663A RID: 26170 RVA: 0x0022AE14 File Offset: 0x00229014
	public unsafe DateTime lastExpirationCheck
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_lastExpirationCheck);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_lastExpirationCheck)) = value;
		}
	}

	// Token: 0x170012F9 RID: 4857
	// (get) Token: 0x0600663B RID: 26171 RVA: 0x0022AE38 File Offset: 0x00229038
	// (set) Token: 0x0600663C RID: 26172 RVA: 0x0022AE60 File Offset: 0x00229060
	public unsafe DateTime lastEmailVerificationCheck
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_lastEmailVerificationCheck);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_lastEmailVerificationCheck)) = value;
		}
	}

	// Token: 0x170012FA RID: 4858
	// (get) Token: 0x0600663D RID: 26173 RVA: 0x0022AE84 File Offset: 0x00229084
	// (set) Token: 0x0600663E RID: 26174 RVA: 0x0022AEAC File Offset: 0x002290AC
	public unsafe DateTime lastWatermarkCheck
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_lastWatermarkCheck);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_lastWatermarkCheck)) = value;
		}
	}

	// Token: 0x170012FB RID: 4859
	// (get) Token: 0x0600663F RID: 26175 RVA: 0x0022AED0 File Offset: 0x002290D0
	// (set) Token: 0x06006640 RID: 26176 RVA: 0x0022AEF8 File Offset: 0x002290F8
	public unsafe DateTime lastLoginAttempt
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_lastLoginAttempt);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_lastLoginAttempt)) = value;
		}
	}

	// Token: 0x170012FC RID: 4860
	// (get) Token: 0x06006641 RID: 26177 RVA: 0x0022AF1C File Offset: 0x0022911C
	// (set) Token: 0x06006642 RID: 26178 RVA: 0x0022AF44 File Offset: 0x00229144
	public unsafe DateTime lastMonthlyRestoreAttempt
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_lastMonthlyRestoreAttempt);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_lastMonthlyRestoreAttempt)) = value;
		}
	}

	// Token: 0x170012FD RID: 4861
	// (get) Token: 0x06006643 RID: 26179 RVA: 0x0022AF68 File Offset: 0x00229168
	// (set) Token: 0x06006644 RID: 26180 RVA: 0x0022AF90 File Offset: 0x00229190
	public unsafe bool ActivatingSubscription
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_ActivatingSubscription);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_ActivatingSubscription)) = value;
		}
	}

	// Token: 0x170012FE RID: 4862
	// (get) Token: 0x06006645 RID: 26181 RVA: 0x0022AFB4 File Offset: 0x002291B4
	// (set) Token: 0x06006646 RID: 26182 RVA: 0x0022AFDC File Offset: 0x002291DC
	public unsafe bool updatingServerTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_updatingServerTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_updatingServerTime)) = value;
		}
	}

	// Token: 0x170012FF RID: 4863
	// (get) Token: 0x06006647 RID: 26183 RVA: 0x0022B000 File Offset: 0x00229200
	// (set) Token: 0x06006648 RID: 26184 RVA: 0x0022B028 File Offset: 0x00229228
	public unsafe DateTime serverTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_serverTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_serverTime)) = value;
		}
	}

	// Token: 0x17001300 RID: 4864
	// (get) Token: 0x06006649 RID: 26185 RVA: 0x0022B04C File Offset: 0x0022924C
	// (set) Token: 0x0600664A RID: 26186 RVA: 0x0022B074 File Offset: 0x00229274
	public unsafe bool hasServerTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_hasServerTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_hasServerTime)) = value;
		}
	}

	// Token: 0x17001301 RID: 4865
	// (get) Token: 0x0600664B RID: 26187 RVA: 0x0022B098 File Offset: 0x00229298
	// (set) Token: 0x0600664C RID: 26188 RVA: 0x0022B0C0 File Offset: 0x002292C0
	public unsafe bool openingUpgradeWindow
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_openingUpgradeWindow);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_openingUpgradeWindow)) = value;
		}
	}

	// Token: 0x17001302 RID: 4866
	// (get) Token: 0x0600664D RID: 26189 RVA: 0x0022B0E4 File Offset: 0x002292E4
	// (set) Token: 0x0600664E RID: 26190 RVA: 0x0022B118 File Offset: 0x00229318
	public unsafe TimeCheatingDetector timeCheatingDetector
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_timeCheatingDetector);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeCheatingDetector>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_timeCheatingDetector), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001303 RID: 4867
	// (get) Token: 0x0600664F RID: 26191 RVA: 0x0022B140 File Offset: 0x00229340
	// (set) Token: 0x06006650 RID: 26192 RVA: 0x0022B168 File Offset: 0x00229368
	public unsafe int field_Private_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
		}
	}

	// Token: 0x17001304 RID: 4868
	// (get) Token: 0x06006651 RID: 26193 RVA: 0x0022B18C File Offset: 0x0022938C
	// (set) Token: 0x06006652 RID: 26194 RVA: 0x0022B1B4 File Offset: 0x002293B4
	public unsafe float field_Private_Single_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Single_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Single_0)) = value;
		}
	}

	// Token: 0x17001305 RID: 4869
	// (get) Token: 0x06006653 RID: 26195 RVA: 0x0022B1D8 File Offset: 0x002293D8
	// (set) Token: 0x06006654 RID: 26196 RVA: 0x0022B200 File Offset: 0x00229400
	public unsafe bool verifySubscriptionComplete
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_verifySubscriptionComplete);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_verifySubscriptionComplete)) = value;
		}
	}

	// Token: 0x17001306 RID: 4870
	// (get) Token: 0x06006655 RID: 26197 RVA: 0x0022B224 File Offset: 0x00229424
	// (set) Token: 0x06006656 RID: 26198 RVA: 0x0022B24C File Offset: 0x0022944C
	public unsafe bool parseInfoUpToDate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_parseInfoUpToDate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_parseInfoUpToDate)) = value;
		}
	}

	// Token: 0x17001307 RID: 4871
	// (get) Token: 0x06006657 RID: 26199 RVA: 0x0022B270 File Offset: 0x00229470
	// (set) Token: 0x06006658 RID: 26200 RVA: 0x0022B2A4 File Offset: 0x002294A4
	public unsafe List<ObjectPublicStDJDFStFBCoGGStInIIUnique> activeDevicesList
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_activeDevicesList);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ObjectPublicStDJDFStFBCoGGStInIIUnique>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_activeDevicesList), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001308 RID: 4872
	// (get) Token: 0x06006659 RID: 26201 RVA: 0x0022B2CC File Offset: 0x002294CC
	// (set) Token: 0x0600665A RID: 26202 RVA: 0x0022B300 File Offset: 0x00229500
	public unsafe List<global::Il2CppSystem.Object> activeDevices
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_activeDevices);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<global::Il2CppSystem.Object>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_activeDevices), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17001309 RID: 4873
	// (get) Token: 0x0600665B RID: 26203 RVA: 0x0022B328 File Offset: 0x00229528
	// (set) Token: 0x0600665C RID: 26204 RVA: 0x0022B350 File Offset: 0x00229550
	public unsafe bool field_Private_Boolean_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Boolean_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
		}
	}

	// Token: 0x1700130A RID: 4874
	// (get) Token: 0x0600665D RID: 26205 RVA: 0x0022B374 File Offset: 0x00229574
	// (set) Token: 0x0600665E RID: 26206 RVA: 0x0022B39C File Offset: 0x0022959C
	public unsafe bool field_Private_Boolean_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Boolean_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
		}
	}

	// Token: 0x1700130B RID: 4875
	// (get) Token: 0x0600665F RID: 26207 RVA: 0x0022B3C0 File Offset: 0x002295C0
	// (set) Token: 0x06006660 RID: 26208 RVA: 0x0022B3E8 File Offset: 0x002295E8
	public unsafe bool purchaseCompleting
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_purchaseCompleting);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_purchaseCompleting)) = value;
		}
	}

	// Token: 0x1700130C RID: 4876
	// (get) Token: 0x06006661 RID: 26209 RVA: 0x0022B40C File Offset: 0x0022960C
	// (set) Token: 0x06006662 RID: 26210 RVA: 0x0022B434 File Offset: 0x00229634
	public unsafe bool field_Private_Boolean_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Boolean_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
		}
	}

	// Token: 0x1700130D RID: 4877
	// (get) Token: 0x06006663 RID: 26211 RVA: 0x0022B458 File Offset: 0x00229658
	// (set) Token: 0x06006664 RID: 26212 RVA: 0x0022B480 File Offset: 0x00229680
	public unsafe int field_Private_Int32_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Int32_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
		}
	}

	// Token: 0x1700130E RID: 4878
	// (get) Token: 0x06006665 RID: 26213 RVA: 0x0022B4A4 File Offset: 0x002296A4
	// (set) Token: 0x06006666 RID: 26214 RVA: 0x0022B4CC File Offset: 0x002296CC
	public unsafe bool field_Private_Boolean_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Boolean_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.NativeFieldInfoPtr_field_Private_Boolean_4)) = value;
		}
	}

	// Token: 0x040053FC RID: 21500
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Account_0;

	// Token: 0x040053FD RID: 21501
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Account_1;

	// Token: 0x040053FE RID: 21502
	private static readonly IntPtr NativeFieldInfoPtr_SceneSingleton;

	// Token: 0x040053FF RID: 21503
	private static readonly IntPtr NativeFieldInfoPtr_MIDIControl;

	// Token: 0x04005400 RID: 21504
	private static readonly IntPtr NativeFieldInfoPtr_UIManager;

	// Token: 0x04005401 RID: 21505
	private static readonly IntPtr NativeFieldInfoPtr_NoteAnimation;

	// Token: 0x04005402 RID: 21506
	private static readonly IntPtr NativeFieldInfoPtr_KeyboardAnimation;

	// Token: 0x04005403 RID: 21507
	private static readonly IntPtr NativeFieldInfoPtr_ParticleAnimation;

	// Token: 0x04005404 RID: 21508
	private static readonly IntPtr NativeFieldInfoPtr_Preferences;

	// Token: 0x04005405 RID: 21509
	private static readonly IntPtr NativeFieldInfoPtr_email;

	// Token: 0x04005406 RID: 21510
	private static readonly IntPtr NativeFieldInfoPtr_password;

	// Token: 0x04005407 RID: 21511
	private static readonly IntPtr NativeFieldInfoPtr_userID;

	// Token: 0x04005408 RID: 21512
	private static readonly IntPtr NativeFieldInfoPtr_parseUser;

	// Token: 0x04005409 RID: 21513
	private static readonly IntPtr NativeFieldInfoPtr_AppleUserID;

	// Token: 0x0400540A RID: 21514
	private static readonly IntPtr NativeFieldInfoPtr_AppleUserEmail;

	// Token: 0x0400540B RID: 21515
	private static readonly IntPtr NativeFieldInfoPtr_AppleUserFullName;

	// Token: 0x0400540C RID: 21516
	private static readonly IntPtr NativeFieldInfoPtr_AppleUserObject;

	// Token: 0x0400540D RID: 21517
	private static readonly IntPtr NativeFieldInfoPtr_LoggedInApple;

	// Token: 0x0400540E RID: 21518
	private static readonly IntPtr NativeFieldInfoPtr_LoginAppleFailed;

	// Token: 0x0400540F RID: 21519
	private static readonly IntPtr NativeFieldInfoPtr_LoggedInAccount;

	// Token: 0x04005410 RID: 21520
	private static readonly IntPtr NativeFieldInfoPtr_loginFailed;

	// Token: 0x04005411 RID: 21521
	private static readonly IntPtr NativeFieldInfoPtr_emailVerified;

	// Token: 0x04005412 RID: 21522
	private static readonly IntPtr NativeFieldInfoPtr_subscriptionActive;

	// Token: 0x04005413 RID: 21523
	private static readonly IntPtr NativeFieldInfoPtr_noRestorePurchasesAlert;

	// Token: 0x04005414 RID: 21524
	private static readonly IntPtr NativeFieldInfoPtr_subscriptionNeedsRenewal;

	// Token: 0x04005415 RID: 21525
	private static readonly IntPtr NativeFieldInfoPtr_subscriptionType;

	// Token: 0x04005416 RID: 21526
	private static readonly IntPtr NativeFieldInfoPtr_subscriptionDevice;

	// Token: 0x04005417 RID: 21527
	private static readonly IntPtr NativeFieldInfoPtr_subscriptionExpiration;

	// Token: 0x04005418 RID: 21528
	private static readonly IntPtr NativeFieldInfoPtr_subscriptionTransactionID;

	// Token: 0x04005419 RID: 21529
	private static readonly IntPtr NativeFieldInfoPtr_subscriptionPurchaseDate;

	// Token: 0x0400541A RID: 21530
	private static readonly IntPtr NativeFieldInfoPtr_maxDevicesAllowed;

	// Token: 0x0400541B RID: 21531
	private static readonly IntPtr NativeFieldInfoPtr_appUnlocked;

	// Token: 0x0400541C RID: 21532
	private static readonly IntPtr NativeFieldInfoPtr_PabblyURL;

	// Token: 0x0400541D RID: 21533
	private static readonly IntPtr NativeFieldInfoPtr_PabblyURLExpiration;

	// Token: 0x0400541E RID: 21534
	private static readonly IntPtr NativeFieldInfoPtr_PabblyCustomerID;

	// Token: 0x0400541F RID: 21535
	private static readonly IntPtr NativeFieldInfoPtr_PabblyPlanID;

	// Token: 0x04005420 RID: 21536
	private static readonly IntPtr NativeFieldInfoPtr_PabblyProductID;

	// Token: 0x04005421 RID: 21537
	private static readonly IntPtr NativeFieldInfoPtr_PurchaseDate;

	// Token: 0x04005422 RID: 21538
	private static readonly IntPtr NativeFieldInfoPtr_UseSignInWithApple;

	// Token: 0x04005423 RID: 21539
	private static readonly IntPtr NativeFieldInfoPtr_SignedInWithApple;

	// Token: 0x04005424 RID: 21540
	private static readonly IntPtr NativeFieldInfoPtr_date;

	// Token: 0x04005425 RID: 21541
	private static readonly IntPtr NativeFieldInfoPtr_expirationDate;

	// Token: 0x04005426 RID: 21542
	private static readonly IntPtr NativeFieldInfoPtr_dateCheckWorked;

	// Token: 0x04005427 RID: 21543
	private static readonly IntPtr NativeFieldInfoPtr_dateCheckOn;

	// Token: 0x04005428 RID: 21544
	private static readonly IntPtr NativeFieldInfoPtr_InstallDate;

	// Token: 0x04005429 RID: 21545
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

	// Token: 0x0400542A RID: 21546
	private static readonly IntPtr NativeFieldInfoPtr_unsuccessfulLogins;

	// Token: 0x0400542B RID: 21547
	private static readonly IntPtr NativeFieldInfoPtr_unsuccessfulLoginAlertShown;

	// Token: 0x0400542C RID: 21548
	private static readonly IntPtr NativeFieldInfoPtr_automatedLoginFailed;

	// Token: 0x0400542D RID: 21549
	private static readonly IntPtr NativeFieldInfoPtr_loggingInUser;

	// Token: 0x0400542E RID: 21550
	private static readonly IntPtr NativeFieldInfoPtr_refreshingSubscription;

	// Token: 0x0400542F RID: 21551
	private static readonly IntPtr NativeFieldInfoPtr_checkingSubscriptionExpiration;

	// Token: 0x04005430 RID: 21552
	private static readonly IntPtr NativeFieldInfoPtr_lastRefreshSubscriptionFromParse;

	// Token: 0x04005431 RID: 21553
	private static readonly IntPtr NativeFieldInfoPtr_lastExpirationCheck;

	// Token: 0x04005432 RID: 21554
	private static readonly IntPtr NativeFieldInfoPtr_lastEmailVerificationCheck;

	// Token: 0x04005433 RID: 21555
	private static readonly IntPtr NativeFieldInfoPtr_lastWatermarkCheck;

	// Token: 0x04005434 RID: 21556
	private static readonly IntPtr NativeFieldInfoPtr_lastLoginAttempt;

	// Token: 0x04005435 RID: 21557
	private static readonly IntPtr NativeFieldInfoPtr_lastMonthlyRestoreAttempt;

	// Token: 0x04005436 RID: 21558
	private static readonly IntPtr NativeFieldInfoPtr_ActivatingSubscription;

	// Token: 0x04005437 RID: 21559
	private static readonly IntPtr NativeFieldInfoPtr_updatingServerTime;

	// Token: 0x04005438 RID: 21560
	private static readonly IntPtr NativeFieldInfoPtr_serverTime;

	// Token: 0x04005439 RID: 21561
	private static readonly IntPtr NativeFieldInfoPtr_hasServerTime;

	// Token: 0x0400543A RID: 21562
	private static readonly IntPtr NativeFieldInfoPtr_openingUpgradeWindow;

	// Token: 0x0400543B RID: 21563
	private static readonly IntPtr NativeFieldInfoPtr_timeCheatingDetector;

	// Token: 0x0400543C RID: 21564
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

	// Token: 0x0400543D RID: 21565
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

	// Token: 0x0400543E RID: 21566
	private static readonly IntPtr NativeFieldInfoPtr_verifySubscriptionComplete;

	// Token: 0x0400543F RID: 21567
	private static readonly IntPtr NativeFieldInfoPtr_parseInfoUpToDate;

	// Token: 0x04005440 RID: 21568
	private static readonly IntPtr NativeFieldInfoPtr_activeDevicesList;

	// Token: 0x04005441 RID: 21569
	private static readonly IntPtr NativeFieldInfoPtr_activeDevices;

	// Token: 0x04005442 RID: 21570
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

	// Token: 0x04005443 RID: 21571
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

	// Token: 0x04005444 RID: 21572
	private static readonly IntPtr NativeFieldInfoPtr_purchaseCompleting;

	// Token: 0x04005445 RID: 21573
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

	// Token: 0x04005446 RID: 21574
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

	// Token: 0x04005447 RID: 21575
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_4;

	// Token: 0x04005448 RID: 21576
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_0;

	// Token: 0x04005449 RID: 21577
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_String_PDM_0;

	// Token: 0x0400544A RID: 21578
	private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_Account_0;

	// Token: 0x0400544B RID: 21579
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_0;

	// Token: 0x0400544C RID: 21580
	private static readonly IntPtr NativeMethodInfoPtr_RefreshSubscriptionFromParse_Public_IEnumerator_Boolean_Boolean_0;

	// Token: 0x0400544D RID: 21581
	private static readonly IntPtr NativeMethodInfoPtr_IsSubscriptionDevice_Public_Boolean_0;

	// Token: 0x0400544E RID: 21582
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_set_Void_Account_PDM_0;

	// Token: 0x0400544F RID: 21583
	private static readonly IntPtr NativeMethodInfoPtr_UpdateActiveDevicesParse_Public_Void_0;

	// Token: 0x04005450 RID: 21584
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x04005451 RID: 21585
	private static readonly IntPtr NativeMethodInfoPtr_ActivateNoUser_Public_Void_DateTime_String_String_Boolean_0;

	// Token: 0x04005452 RID: 21586
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x04005453 RID: 21587
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x04005454 RID: 21588
	private static readonly IntPtr NativeMethodInfoPtr_GetNameForCurrentDevice_Public_String_0;

	// Token: 0x04005455 RID: 21589
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

	// Token: 0x04005456 RID: 21590
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_1;

	// Token: 0x04005457 RID: 21591
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

	// Token: 0x04005458 RID: 21592
	private static readonly IntPtr NativeMethodInfoPtr_UpdateServerTime_Public_IEnumerator_0;

	// Token: 0x04005459 RID: 21593
	private static readonly IntPtr NativeMethodInfoPtr_AddActiveDevice_Public_Void_List_1_String_0;

	// Token: 0x0400545A RID: 21594
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_0;

	// Token: 0x0400545B RID: 21595
	private static readonly IntPtr NativeMethodInfoPtr_ActivateSubscription_Public_IEnumerator_0;

	// Token: 0x0400545C RID: 21596
	private static readonly IntPtr NativeMethodInfoPtr_ClearActivationPrefs_Public_Void_0;

	// Token: 0x0400545D RID: 21597
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_5;

	// Token: 0x0400545E RID: 21598
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_Boolean_Boolean_PDM_0;

	// Token: 0x0400545F RID: 21599
	private static readonly IntPtr NativeMethodInfoPtr_Apple_Public_Void_String_0;

	// Token: 0x04005460 RID: 21600
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_String_PDM_0;

	// Token: 0x04005461 RID: 21601
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_6;

	// Token: 0x04005462 RID: 21602
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x04005463 RID: 21603
	private static readonly IntPtr NativeMethodInfoPtr_CheckSubscription_Public_Void_Boolean_0;

	// Token: 0x04005464 RID: 21604
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_7;

	// Token: 0x04005465 RID: 21605
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x04005466 RID: 21606
	private static readonly IntPtr NativeMethodInfoPtr_Google_Public_Void_String_String_String_0;

	// Token: 0x04005467 RID: 21607
	private static readonly IntPtr NativeMethodInfoPtr_LogInUser_Public_IEnumerator_String_String_Boolean_Boolean_0;

	// Token: 0x04005468 RID: 21608
	private static readonly IntPtr NativeMethodInfoPtr_UpdateUnreachableTimeLeftText_Public_Void_Boolean_0;

	// Token: 0x04005469 RID: 21609
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_List_1_String_PDM_0;

	// Token: 0x0400546A RID: 21610
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_8;

	// Token: 0x0400546B RID: 21611
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_2;

	// Token: 0x0400546C RID: 21612
	private static readonly IntPtr NativeMethodInfoPtr_DeactivateDevice_Public_IEnumerator_String_Boolean_0;

	// Token: 0x0400546D RID: 21613
	private static readonly IntPtr NativeMethodInfoPtr_SignOut_Public_Void_Boolean_Boolean_0;

	// Token: 0x0400546E RID: 21614
	private static readonly IntPtr NativeMethodInfoPtr_LoginSuccessful_Public_Void_String_String_Boolean_Exception_0;

	// Token: 0x0400546F RID: 21615
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_9;

	// Token: 0x04005470 RID: 21616
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_3;

	// Token: 0x04005471 RID: 21617
	private static readonly IntPtr NativeMethodInfoPtr_CreateAccount_Public_IEnumerator_String_String_0;

	// Token: 0x04005472 RID: 21618
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_4;

	// Token: 0x04005473 RID: 21619
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_10;

	// Token: 0x04005474 RID: 21620
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_0;

	// Token: 0x04005475 RID: 21621
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_11;

	// Token: 0x04005476 RID: 21622
	private static readonly IntPtr NativeMethodInfoPtr_DeleteAccount_Public_Void_0;

	// Token: 0x04005477 RID: 21623
	private static readonly IntPtr NativeMethodInfoPtr_CheckForEmailVerification_Public_IEnumerator_0;

	// Token: 0x04005478 RID: 21624
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_12;

	// Token: 0x04005479 RID: 21625
	private static readonly IntPtr NativeMethodInfoPtr_CheckMacSubscription_Public_IEnumerator_0;

	// Token: 0x0400547A RID: 21626
	private static readonly IntPtr NativeMethodInfoPtr_CheckSubscriptionExpiration_Public_IEnumerator_0;

	// Token: 0x0400547B RID: 21627
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_1;

	// Token: 0x0400547C RID: 21628
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_1;

	// Token: 0x0400547D RID: 21629
	private static readonly IntPtr NativeMethodInfoPtr_TooManyDevicesAlert_Public_Void_Boolean_0;

	// Token: 0x0400547E RID: 21630
	private static readonly IntPtr NativeMethodInfoPtr_PurchaseComplete_Public_Void_Product_1;

	// Token: 0x0400547F RID: 21631
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Task_1_Object_PDM_5;

	// Token: 0x04005480 RID: 21632
	private static readonly IntPtr NativeMethodInfoPtr_PurchaseComplete_Public_IEnumerator_String_String_Product_String_0;

	// Token: 0x04005481 RID: 21633
	private static readonly IntPtr NativeMethodInfoPtr_CheckDeviceCount_Public_Void_0;

	// Token: 0x04005482 RID: 21634
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04005483 RID: 21635
	private static readonly IntPtr NativeMethodInfoPtr_GetInfoForDevice_Public_Il2CppStringArray_Int32_0;

	// Token: 0x04005484 RID: 21636
	private static readonly IntPtr NativeMethodInfoPtr_SubscriptionActivatedAlert_Public_Void_0;

	// Token: 0x04005485 RID: 21637
	private static readonly IntPtr NativeMethodInfoPtr_UpdateUnreachableTime_Public_Void_0;

	// Token: 0x04005486 RID: 21638
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_13;

	// Token: 0x04005487 RID: 21639
	private static readonly IntPtr NativeMethodInfoPtr_DeactivateDeviceButtonAction_Public_Void_0;

	// Token: 0x04005488 RID: 21640
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_2;

	// Token: 0x04005489 RID: 21641
	private static readonly IntPtr NativeMethodInfoPtr_IsApplePlatform_Public_Boolean_0;

	// Token: 0x0400548A RID: 21642
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_14;

	// Token: 0x0400548B RID: 21643
	private static readonly IntPtr NativeMethodInfoPtr_UpdateActiveDevices_Public_Void_0;

	// Token: 0x0400548C RID: 21644
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_IEnumerator_PDM_1;

	// Token: 0x0400548D RID: 21645
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x0400548E RID: 21646
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_2;

	// Token: 0x0400548F RID: 21647
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_PDM_0;

	// Token: 0x04005490 RID: 21648
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PDM_3;

	// Token: 0x04005491 RID: 21649
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x04005492 RID: 21650
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Product_0;

	// Token: 0x04005493 RID: 21651
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_15;

	// Token: 0x04005494 RID: 21652
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_16;

	// Token: 0x04005495 RID: 21653
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_17;

	// Token: 0x04005496 RID: 21654
	private static readonly IntPtr NativeMethodInfoPtr_GetDeviceIdentifierFromModalScroller_Public_String_0;

	// Token: 0x04005497 RID: 21655
	private static readonly IntPtr NativeMethodInfoPtr_UpdateServerTimeWithInternetCheck_Public_IEnumerator_0;

	// Token: 0x02000223 RID: 547
	[ObfuscatedName("Account/BNPJMIBBDGE")]
	public sealed class ObjectNPrivateSealedAcStempaStBotrTasiUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06006667 RID: 26215 RVA: 0x0022B4F0 File Offset: 0x002296F0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedAcStempaStBotrTasiUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006668 RID: 26216 RVA: 0x0022B53C File Offset: 0x0022973C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 239721, XrefRangeEnd = 239739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_Task_1_Object_PDM_0(Task<global::Il2CppSystem.Object> t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeMethodInfoPtr_Method_Internal_Void_Task_1_Object_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006669 RID: 26217 RVA: 0x0022B598 File Offset: 0x00229798
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 239739, XrefRangeEnd = 239742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600666A RID: 26218 RVA: 0x0022B5E8 File Offset: 0x002297E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 239742, XrefRangeEnd = 239744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600666B RID: 26219 RVA: 0x0022B62C File Offset: 0x0022982C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 239744, XrefRangeEnd = 239748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600666C RID: 26220 RVA: 0x0022B670 File Offset: 0x00229870
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedAcStempaStBotrTasiUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "BNPJMIBBDGE");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeFieldInfoPtr_emailInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique>.NativeClassPtr, "emailInput");
			Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeFieldInfoPtr_passwordInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique>.NativeClassPtr, "passwordInput");
			Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeFieldInfoPtr_transferSubscription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique>.NativeClassPtr, "transferSubscription");
			Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeFieldInfoPtr_signUpTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique>.NativeClassPtr, "signUpTask");
			Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique>.NativeClassPtr, 100680159);
			Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeMethodInfoPtr_Method_Internal_Void_Task_1_Object_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique>.NativeClassPtr, 100680160);
			Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique>.NativeClassPtr, 100680161);
			Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique>.NativeClassPtr, 100680162);
			Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique>.NativeClassPtr, 100680163);
		}

		// Token: 0x0600666D RID: 26221 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedAcStempaStBotrTasiUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001310 RID: 4880
		// (get) Token: 0x0600666E RID: 26222 RVA: 0x0022B764 File Offset: 0x00229964
		// (set) Token: 0x0600666F RID: 26223 RVA: 0x0022B798 File Offset: 0x00229998
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001311 RID: 4881
		// (get) Token: 0x06006670 RID: 26224 RVA: 0x0022B7C0 File Offset: 0x002299C0
		// (set) Token: 0x06006671 RID: 26225 RVA: 0x0022B7E9 File Offset: 0x002299E9
		public unsafe string emailInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeFieldInfoPtr_emailInput);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeFieldInfoPtr_emailInput), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001312 RID: 4882
		// (get) Token: 0x06006672 RID: 26226 RVA: 0x0022B810 File Offset: 0x00229A10
		// (set) Token: 0x06006673 RID: 26227 RVA: 0x0022B839 File Offset: 0x00229A39
		public unsafe string passwordInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeFieldInfoPtr_passwordInput);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeFieldInfoPtr_passwordInput), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001313 RID: 4883
		// (get) Token: 0x06006674 RID: 26228 RVA: 0x0022B860 File Offset: 0x00229A60
		// (set) Token: 0x06006675 RID: 26229 RVA: 0x0022B888 File Offset: 0x00229A88
		public unsafe bool transferSubscription
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeFieldInfoPtr_transferSubscription);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeFieldInfoPtr_transferSubscription)) = value;
			}
		}

		// Token: 0x17001314 RID: 4884
		// (get) Token: 0x06006676 RID: 26230 RVA: 0x0022B8AC File Offset: 0x00229AAC
		// (set) Token: 0x06006677 RID: 26231 RVA: 0x0022B8E0 File Offset: 0x00229AE0
		public unsafe Task signUpTask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeFieldInfoPtr_signUpTask);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique.NativeFieldInfoPtr_signUpTask), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005498 RID: 21656
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x04005499 RID: 21657
		private static readonly IntPtr NativeFieldInfoPtr_emailInput;

		// Token: 0x0400549A RID: 21658
		private static readonly IntPtr NativeFieldInfoPtr_passwordInput;

		// Token: 0x0400549B RID: 21659
		private static readonly IntPtr NativeFieldInfoPtr_transferSubscription;

		// Token: 0x0400549C RID: 21660
		private static readonly IntPtr NativeFieldInfoPtr_signUpTask;

		// Token: 0x0400549D RID: 21661
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400549E RID: 21662
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_Task_1_Object_PDM_0;

		// Token: 0x0400549F RID: 21663
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;

		// Token: 0x040054A0 RID: 21664
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;

		// Token: 0x040054A1 RID: 21665
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_1;
	}

	// Token: 0x02000224 RID: 548
	[ObfuscatedName("Account/CPJBFAKKMDI")]
	public sealed class ObjectNPrivateSealedTa1ObtObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06006678 RID: 26232 RVA: 0x0022B908 File Offset: 0x00229B08
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedTa1ObtObUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1ObtObUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedTa1ObtObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006679 RID: 26233 RVA: 0x0022B954 File Offset: 0x00229B54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 239748, XrefRangeEnd = 239776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedTa1ObtObUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600667A RID: 26234 RVA: 0x0022B998 File Offset: 0x00229B98
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedTa1ObtObUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1ObtObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "CPJBFAKKMDI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1ObtObUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedTa1ObtObUnique.NativeFieldInfoPtr_t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1ObtObUnique>.NativeClassPtr, "t");
			Account.ObjectNPrivateSealedTa1ObtObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedAcStempaStBotrTasiUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1ObtObUnique>.NativeClassPtr, "CS$<>8__locals1");
			Account.ObjectNPrivateSealedTa1ObtObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1ObtObUnique>.NativeClassPtr, 100680164);
			Account.ObjectNPrivateSealedTa1ObtObUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1ObtObUnique>.NativeClassPtr, 100680165);
		}

		// Token: 0x0600667B RID: 26235 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedTa1ObtObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001315 RID: 4885
		// (get) Token: 0x0600667C RID: 26236 RVA: 0x0022BA14 File Offset: 0x00229C14
		// (set) Token: 0x0600667D RID: 26237 RVA: 0x0022BA48 File Offset: 0x00229C48
		public unsafe Task<global::Il2CppSystem.Object> t
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTa1ObtObUnique.NativeFieldInfoPtr_t);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<global::Il2CppSystem.Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTa1ObtObUnique.NativeFieldInfoPtr_t), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001316 RID: 4886
		// (get) Token: 0x0600667E RID: 26238 RVA: 0x0022BA70 File Offset: 0x00229C70
		// (set) Token: 0x0600667F RID: 26239 RVA: 0x0022BAA4 File Offset: 0x00229CA4
		public unsafe Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique field_Public_ObjectNPrivateSealedAcStempaStBotrTasiUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTa1ObtObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedAcStempaStBotrTasiUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTa1ObtObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedAcStempaStBotrTasiUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040054A2 RID: 21666
		private static readonly IntPtr NativeFieldInfoPtr_t;

		// Token: 0x040054A3 RID: 21667
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedAcStempaStBotrTasiUnique_0;

		// Token: 0x040054A4 RID: 21668
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040054A5 RID: 21669
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;
	}

	// Token: 0x02000225 RID: 549
	[ObfuscatedName("Account/LGEHCGIMDJN")]
	public sealed class ObjectNPrivateSealedStreObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06006680 RID: 26240 RVA: 0x0022BACC File Offset: 0x00229CCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 239776, XrefRangeEnd = 239781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedStreObUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006681 RID: 26241 RVA: 0x0022BB10 File Offset: 0x00229D10
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedStreObUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedStreObUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedStreObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006682 RID: 26242 RVA: 0x0022BB5C File Offset: 0x00229D5C
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedStreObUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedStreObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "LGEHCGIMDJN");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedStreObUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedStreObUnique.NativeFieldInfoPtr_result = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedStreObUnique>.NativeClassPtr, "result");
			Account.ObjectNPrivateSealedStreObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedTa1ObtObUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedStreObUnique>.NativeClassPtr, "CS$<>8__locals2");
			Account.ObjectNPrivateSealedStreObUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedStreObUnique>.NativeClassPtr, 100680166);
			Account.ObjectNPrivateSealedStreObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedStreObUnique>.NativeClassPtr, 100680167);
		}

		// Token: 0x06006683 RID: 26243 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedStreObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001317 RID: 4887
		// (get) Token: 0x06006684 RID: 26244 RVA: 0x0022BBD8 File Offset: 0x00229DD8
		// (set) Token: 0x06006685 RID: 26245 RVA: 0x0022BC01 File Offset: 0x00229E01
		public unsafe string result
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedStreObUnique.NativeFieldInfoPtr_result);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedStreObUnique.NativeFieldInfoPtr_result), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001318 RID: 4888
		// (get) Token: 0x06006686 RID: 26246 RVA: 0x0022BC28 File Offset: 0x00229E28
		// (set) Token: 0x06006687 RID: 26247 RVA: 0x0022BC5C File Offset: 0x00229E5C
		public unsafe Account.ObjectNPrivateSealedTa1ObtObUnique field_Public_ObjectNPrivateSealedTa1ObtObUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedStreObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedTa1ObtObUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account.ObjectNPrivateSealedTa1ObtObUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedStreObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedTa1ObtObUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040054A6 RID: 21670
		private static readonly IntPtr NativeFieldInfoPtr_result;

		// Token: 0x040054A7 RID: 21671
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedTa1ObtObUnique_0;

		// Token: 0x040054A8 RID: 21672
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;

		// Token: 0x040054A9 RID: 21673
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x02000226 RID: 550
	[ObfuscatedName("Account/ODDBJCEBFGH")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06006688 RID: 26248 RVA: 0x0022BC84 File Offset: 0x00229E84
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006689 RID: 26249 RVA: 0x0022BCE4 File Offset: 0x00229EE4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600668A RID: 26250 RVA: 0x0022BD28 File Offset: 0x00229F28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 239781, XrefRangeEnd = 239865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700131F RID: 4895
		// (get) Token: 0x0600668B RID: 26251 RVA: 0x0022BD78 File Offset: 0x00229F78
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600668C RID: 26252 RVA: 0x0022BDD0 File Offset: 0x00229FD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 239865, XrefRangeEnd = 239871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001320 RID: 4896
		// (get) Token: 0x0600668D RID: 26253 RVA: 0x0022BE14 File Offset: 0x0022A014
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600668E RID: 26254 RVA: 0x0022BE6C File Offset: 0x0022A06C
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "ODDBJCEBFGH");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique>.NativeClassPtr, "<>1__state");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique>.NativeClassPtr, "<>2__current");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr_emailInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique>.NativeClassPtr, "emailInput");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr_passwordInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique>.NativeClassPtr, "passwordInput");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique>.NativeClassPtr, "<>8__1");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique>.NativeClassPtr, 100680168);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique>.NativeClassPtr, 100680169);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique>.NativeClassPtr, 100680170);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique>.NativeClassPtr, 100680171);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique>.NativeClassPtr, 100680172);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique>.NativeClassPtr, 100680173);
		}

		// Token: 0x0600668F RID: 26255 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001319 RID: 4889
		// (get) Token: 0x06006690 RID: 26256 RVA: 0x0022BF88 File Offset: 0x0022A188
		// (set) Token: 0x06006691 RID: 26257 RVA: 0x0022BFB0 File Offset: 0x0022A1B0
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700131A RID: 4890
		// (get) Token: 0x06006692 RID: 26258 RVA: 0x0022BFD4 File Offset: 0x0022A1D4
		// (set) Token: 0x06006693 RID: 26259 RVA: 0x0022C008 File Offset: 0x0022A208
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700131B RID: 4891
		// (get) Token: 0x06006694 RID: 26260 RVA: 0x0022C030 File Offset: 0x0022A230
		// (set) Token: 0x06006695 RID: 26261 RVA: 0x0022C064 File Offset: 0x0022A264
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700131C RID: 4892
		// (get) Token: 0x06006696 RID: 26262 RVA: 0x0022C08C File Offset: 0x0022A28C
		// (set) Token: 0x06006697 RID: 26263 RVA: 0x0022C0B5 File Offset: 0x0022A2B5
		public unsafe string emailInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr_emailInput);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr_emailInput), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700131D RID: 4893
		// (get) Token: 0x06006698 RID: 26264 RVA: 0x0022C0DC File Offset: 0x0022A2DC
		// (set) Token: 0x06006699 RID: 26265 RVA: 0x0022C105 File Offset: 0x0022A305
		public unsafe string passwordInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr_passwordInput);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr_passwordInput), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700131E RID: 4894
		// (get) Token: 0x0600669A RID: 26266 RVA: 0x0022C12C File Offset: 0x0022A32C
		// (set) Token: 0x0600669B RID: 26267 RVA: 0x0022C160 File Offset: 0x0022A360
		public unsafe Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique __8__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr___8__1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account.ObjectNPrivateSealedAcStempaStBotrTasiUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStempaStObObObUnique.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040054AA RID: 21674
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040054AB RID: 21675
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x040054AC RID: 21676
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x040054AD RID: 21677
		private static readonly IntPtr NativeFieldInfoPtr_emailInput;

		// Token: 0x040054AE RID: 21678
		private static readonly IntPtr NativeFieldInfoPtr_passwordInput;

		// Token: 0x040054AF RID: 21679
		private static readonly IntPtr NativeFieldInfoPtr___8__1;

		// Token: 0x040054B0 RID: 21680
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040054B1 RID: 21681
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x040054B2 RID: 21682
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x040054B3 RID: 21683
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x040054B4 RID: 21684
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x040054B5 RID: 21685
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x02000227 RID: 551
	[ObfuscatedName("Account/GCLHOLAAPAB")]
	public sealed class ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600669C RID: 26268 RVA: 0x0022C188 File Offset: 0x0022A388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 239871, XrefRangeEnd = 239873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600669D RID: 26269 RVA: 0x0022C1CC File Offset: 0x0022A3CC
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600669E RID: 26270 RVA: 0x0022C21C File Offset: 0x0022A41C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 239873, XrefRangeEnd = 239875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600669F RID: 26271 RVA: 0x0022C260 File Offset: 0x0022A460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060066A0 RID: 26272 RVA: 0x0022C2A4 File Offset: 0x0022A4A4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060066A1 RID: 26273 RVA: 0x0022C2F0 File Offset: 0x0022A4F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060066A2 RID: 26274 RVA: 0x0022C334 File Offset: 0x0022A534
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "GCLHOLAAPAB");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr_emailInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr, "emailInput");
			Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr_automatedLogin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr, "automatedLogin");
			Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr_passwordInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr, "passwordInput");
			Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr___9__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr, "<>9__3");
			Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr___9__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr, "<>9__7");
			Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr___9__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr, "<>9__4");
			Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr, 100680174);
			Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr, 100680175);
			Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr, 100680176);
			Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr, 100680177);
			Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr, 100680178);
			Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>.NativeClassPtr, 100680179);
		}

		// Token: 0x060066A3 RID: 26275 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001321 RID: 4897
		// (get) Token: 0x060066A4 RID: 26276 RVA: 0x0022C464 File Offset: 0x0022A664
		// (set) Token: 0x060066A5 RID: 26277 RVA: 0x0022C498 File Offset: 0x0022A698
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001322 RID: 4898
		// (get) Token: 0x060066A6 RID: 26278 RVA: 0x0022C4C0 File Offset: 0x0022A6C0
		// (set) Token: 0x060066A7 RID: 26279 RVA: 0x0022C4E9 File Offset: 0x0022A6E9
		public unsafe string emailInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr_emailInput);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr_emailInput), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001323 RID: 4899
		// (get) Token: 0x060066A8 RID: 26280 RVA: 0x0022C510 File Offset: 0x0022A710
		// (set) Token: 0x060066A9 RID: 26281 RVA: 0x0022C538 File Offset: 0x0022A738
		public unsafe bool automatedLogin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr_automatedLogin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr_automatedLogin)) = value;
			}
		}

		// Token: 0x17001324 RID: 4900
		// (get) Token: 0x060066AA RID: 26282 RVA: 0x0022C55C File Offset: 0x0022A75C
		// (set) Token: 0x060066AB RID: 26283 RVA: 0x0022C585 File Offset: 0x0022A785
		public unsafe string passwordInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr_passwordInput);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr_passwordInput), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001325 RID: 4901
		// (get) Token: 0x060066AC RID: 26284 RVA: 0x0022C5AC File Offset: 0x0022A7AC
		// (set) Token: 0x060066AD RID: 26285 RVA: 0x0022C5E0 File Offset: 0x0022A7E0
		public unsafe Action __9__3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr___9__3);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr___9__3), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001326 RID: 4902
		// (get) Token: 0x060066AE RID: 26286 RVA: 0x0022C608 File Offset: 0x0022A808
		// (set) Token: 0x060066AF RID: 26287 RVA: 0x0022C63C File Offset: 0x0022A83C
		public unsafe Action __9__7
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr___9__7);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr___9__7), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001327 RID: 4903
		// (get) Token: 0x060066B0 RID: 26288 RVA: 0x0022C664 File Offset: 0x0022A864
		// (set) Token: 0x060066B1 RID: 26289 RVA: 0x0022C698 File Offset: 0x0022A898
		public unsafe Action __9__4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr___9__4);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique.NativeFieldInfoPtr___9__4), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040054B6 RID: 21686
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x040054B7 RID: 21687
		private static readonly IntPtr NativeFieldInfoPtr_emailInput;

		// Token: 0x040054B8 RID: 21688
		private static readonly IntPtr NativeFieldInfoPtr_automatedLogin;

		// Token: 0x040054B9 RID: 21689
		private static readonly IntPtr NativeFieldInfoPtr_passwordInput;

		// Token: 0x040054BA RID: 21690
		private static readonly IntPtr NativeFieldInfoPtr___9__3;

		// Token: 0x040054BB RID: 21691
		private static readonly IntPtr NativeFieldInfoPtr___9__7;

		// Token: 0x040054BC RID: 21692
		private static readonly IntPtr NativeFieldInfoPtr___9__4;

		// Token: 0x040054BD RID: 21693
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;

		// Token: 0x040054BE RID: 21694
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;

		// Token: 0x040054BF RID: 21695
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_1;

		// Token: 0x040054C0 RID: 21696
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_2;

		// Token: 0x040054C1 RID: 21697
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040054C2 RID: 21698
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_3;
	}

	// Token: 0x02000228 RID: 552
	[ObfuscatedName("Account/IBGLEMJLENL")]
	public sealed class ObjectNPrivateSealedCacaObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060066B2 RID: 26290 RVA: 0x0022C6C0 File Offset: 0x0022A8C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 239875, XrefRangeEnd = 239923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_Task_1_ParseUser_PDM_0(Task<ParseUser> t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedCacaObUnique.NativeMethodInfoPtr_Method_Internal_Void_Task_1_ParseUser_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060066B3 RID: 26291 RVA: 0x0022C71C File Offset: 0x0022A91C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedCacaObUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedCacaObUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedCacaObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060066B4 RID: 26292 RVA: 0x0022C768 File Offset: 0x0022A968
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedCacaObUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedCacaObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "IBGLEMJLENL");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedCacaObUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedCacaObUnique.NativeFieldInfoPtr_cancelTokenSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedCacaObUnique>.NativeClassPtr, "cancelTokenSource");
			Account.ObjectNPrivateSealedCacaObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedCacaObUnique>.NativeClassPtr, "CS$<>8__locals1");
			Account.ObjectNPrivateSealedCacaObUnique.NativeMethodInfoPtr_Method_Internal_Void_Task_1_ParseUser_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedCacaObUnique>.NativeClassPtr, 100680180);
			Account.ObjectNPrivateSealedCacaObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedCacaObUnique>.NativeClassPtr, 100680181);
		}

		// Token: 0x060066B5 RID: 26293 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedCacaObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001328 RID: 4904
		// (get) Token: 0x060066B6 RID: 26294 RVA: 0x0022C7E4 File Offset: 0x0022A9E4
		// (set) Token: 0x060066B7 RID: 26295 RVA: 0x0022C818 File Offset: 0x0022AA18
		public unsafe CancellationTokenSource cancelTokenSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedCacaObUnique.NativeFieldInfoPtr_cancelTokenSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedCacaObUnique.NativeFieldInfoPtr_cancelTokenSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001329 RID: 4905
		// (get) Token: 0x060066B8 RID: 26296 RVA: 0x0022C840 File Offset: 0x0022AA40
		// (set) Token: 0x060066B9 RID: 26297 RVA: 0x0022C874 File Offset: 0x0022AA74
		public unsafe Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique field_Public_ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedCacaObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedCacaObUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040054C3 RID: 21699
		private static readonly IntPtr NativeFieldInfoPtr_cancelTokenSource;

		// Token: 0x040054C4 RID: 21700
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique_0;

		// Token: 0x040054C5 RID: 21701
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_Task_1_ParseUser_PDM_0;

		// Token: 0x040054C6 RID: 21702
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x02000229 RID: 553
	[ObfuscatedName("Account/GAJKEBHGMIG")]
	public sealed class ObjectNPrivateSealedTa1PatObAcUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060066BA RID: 26298 RVA: 0x0022C89C File Offset: 0x0022AA9C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedTa1PatObAcUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1PatObAcUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedTa1PatObAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060066BB RID: 26299 RVA: 0x0022C8E8 File Offset: 0x0022AAE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 239923, XrefRangeEnd = 239929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedTa1PatObAcUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060066BC RID: 26300 RVA: 0x0022C92C File Offset: 0x0022AB2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 239929, XrefRangeEnd = 239949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_Task_1_Boolean_PDM_0(Task<bool> existsT)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(existsT);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedTa1PatObAcUnique.NativeMethodInfoPtr_Method_Internal_Void_Task_1_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060066BD RID: 26301 RVA: 0x0022C988 File Offset: 0x0022AB88
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedTa1PatObAcUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1PatObAcUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "GAJKEBHGMIG");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1PatObAcUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedTa1PatObAcUnique.NativeFieldInfoPtr_t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1PatObAcUnique>.NativeClassPtr, "t");
			Account.ObjectNPrivateSealedTa1PatObAcUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedCacaObUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1PatObAcUnique>.NativeClassPtr, "CS$<>8__locals2");
			Account.ObjectNPrivateSealedTa1PatObAcUnique.NativeFieldInfoPtr___9__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1PatObAcUnique>.NativeClassPtr, "<>9__6");
			Account.ObjectNPrivateSealedTa1PatObAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1PatObAcUnique>.NativeClassPtr, 100680182);
			Account.ObjectNPrivateSealedTa1PatObAcUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1PatObAcUnique>.NativeClassPtr, 100680183);
			Account.ObjectNPrivateSealedTa1PatObAcUnique.NativeMethodInfoPtr_Method_Internal_Void_Task_1_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1PatObAcUnique>.NativeClassPtr, 100680184);
		}

		// Token: 0x060066BE RID: 26302 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedTa1PatObAcUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700132A RID: 4906
		// (get) Token: 0x060066BF RID: 26303 RVA: 0x0022CA2C File Offset: 0x0022AC2C
		// (set) Token: 0x060066C0 RID: 26304 RVA: 0x0022CA60 File Offset: 0x0022AC60
		public unsafe Task<ParseUser> t
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTa1PatObAcUnique.NativeFieldInfoPtr_t);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTa1PatObAcUnique.NativeFieldInfoPtr_t), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700132B RID: 4907
		// (get) Token: 0x060066C1 RID: 26305 RVA: 0x0022CA88 File Offset: 0x0022AC88
		// (set) Token: 0x060066C2 RID: 26306 RVA: 0x0022CABC File Offset: 0x0022ACBC
		public unsafe Account.ObjectNPrivateSealedCacaObUnique field_Public_ObjectNPrivateSealedCacaObUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTa1PatObAcUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedCacaObUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account.ObjectNPrivateSealedCacaObUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTa1PatObAcUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedCacaObUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700132C RID: 4908
		// (get) Token: 0x060066C3 RID: 26307 RVA: 0x0022CAE4 File Offset: 0x0022ACE4
		// (set) Token: 0x060066C4 RID: 26308 RVA: 0x0022CB18 File Offset: 0x0022AD18
		public unsafe Action __9__6
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTa1PatObAcUnique.NativeFieldInfoPtr___9__6);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTa1PatObAcUnique.NativeFieldInfoPtr___9__6), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040054C7 RID: 21703
		private static readonly IntPtr NativeFieldInfoPtr_t;

		// Token: 0x040054C8 RID: 21704
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectNPrivateSealedCacaObUnique_0;

		// Token: 0x040054C9 RID: 21705
		private static readonly IntPtr NativeFieldInfoPtr___9__6;

		// Token: 0x040054CA RID: 21706
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040054CB RID: 21707
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;

		// Token: 0x040054CC RID: 21708
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_Task_1_Boolean_PDM_0;
	}

	// Token: 0x0200022A RID: 554
	[ObfuscatedName("Account/GDHLDAHBALD")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060066C5 RID: 26309 RVA: 0x0022CB40 File Offset: 0x0022AD40
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060066C6 RID: 26310 RVA: 0x0022CBA0 File Offset: 0x0022ADA0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060066C7 RID: 26311 RVA: 0x0022CBE4 File Offset: 0x0022ADE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 239949, XrefRangeEnd = 240030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001335 RID: 4917
		// (get) Token: 0x060066C8 RID: 26312 RVA: 0x0022CC34 File Offset: 0x0022AE34
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060066C9 RID: 26313 RVA: 0x0022CC8C File Offset: 0x0022AE8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240030, XrefRangeEnd = 240036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001336 RID: 4918
		// (get) Token: 0x060066CA RID: 26314 RVA: 0x0022CCD0 File Offset: 0x0022AED0
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060066CB RID: 26315 RVA: 0x0022CD28 File Offset: 0x0022AF28
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "GDHLDAHBALD");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr, "<>1__state");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr, "<>2__current");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_emailInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr, "emailInput");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_automatedLogin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr, "automatedLogin");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_passwordInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr, "passwordInput");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr, "<>8__1");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_initialLogin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr, "initialLogin");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr, 100680185);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr, 100680186);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr, 100680187);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr, 100680188);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr, 100680189);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique>.NativeClassPtr, 100680190);
		}

		// Token: 0x060066CC RID: 26316 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700132D RID: 4909
		// (get) Token: 0x060066CD RID: 26317 RVA: 0x0022CE6C File Offset: 0x0022B06C
		// (set) Token: 0x060066CE RID: 26318 RVA: 0x0022CE94 File Offset: 0x0022B094
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700132E RID: 4910
		// (get) Token: 0x060066CF RID: 26319 RVA: 0x0022CEB8 File Offset: 0x0022B0B8
		// (set) Token: 0x060066D0 RID: 26320 RVA: 0x0022CEEC File Offset: 0x0022B0EC
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700132F RID: 4911
		// (get) Token: 0x060066D1 RID: 26321 RVA: 0x0022CF14 File Offset: 0x0022B114
		// (set) Token: 0x060066D2 RID: 26322 RVA: 0x0022CF48 File Offset: 0x0022B148
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001330 RID: 4912
		// (get) Token: 0x060066D3 RID: 26323 RVA: 0x0022CF70 File Offset: 0x0022B170
		// (set) Token: 0x060066D4 RID: 26324 RVA: 0x0022CF99 File Offset: 0x0022B199
		public unsafe string emailInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_emailInput);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_emailInput), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001331 RID: 4913
		// (get) Token: 0x060066D5 RID: 26325 RVA: 0x0022CFC0 File Offset: 0x0022B1C0
		// (set) Token: 0x060066D6 RID: 26326 RVA: 0x0022CFE8 File Offset: 0x0022B1E8
		public unsafe bool automatedLogin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_automatedLogin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_automatedLogin)) = value;
			}
		}

		// Token: 0x17001332 RID: 4914
		// (get) Token: 0x060066D7 RID: 26327 RVA: 0x0022D00C File Offset: 0x0022B20C
		// (set) Token: 0x060066D8 RID: 26328 RVA: 0x0022D035 File Offset: 0x0022B235
		public unsafe string passwordInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_passwordInput);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_passwordInput), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001333 RID: 4915
		// (get) Token: 0x060066D9 RID: 26329 RVA: 0x0022D05C File Offset: 0x0022B25C
		// (set) Token: 0x060066DA RID: 26330 RVA: 0x0022D090 File Offset: 0x0022B290
		public unsafe Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique __8__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr___8__1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account.ObjectNPrivateSealedAcStemBoaupaStAcAcAcUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001334 RID: 4916
		// (get) Token: 0x060066DB RID: 26331 RVA: 0x0022D0B8 File Offset: 0x0022B2B8
		// (set) Token: 0x060066DC RID: 26332 RVA: 0x0022D0E0 File Offset: 0x0022B2E0
		public unsafe bool initialLogin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_initialLogin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStemBoaupaStinUnique.NativeFieldInfoPtr_initialLogin)) = value;
			}
		}

		// Token: 0x040054CD RID: 21709
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040054CE RID: 21710
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x040054CF RID: 21711
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x040054D0 RID: 21712
		private static readonly IntPtr NativeFieldInfoPtr_emailInput;

		// Token: 0x040054D1 RID: 21713
		private static readonly IntPtr NativeFieldInfoPtr_automatedLogin;

		// Token: 0x040054D2 RID: 21714
		private static readonly IntPtr NativeFieldInfoPtr_passwordInput;

		// Token: 0x040054D3 RID: 21715
		private static readonly IntPtr NativeFieldInfoPtr___8__1;

		// Token: 0x040054D4 RID: 21716
		private static readonly IntPtr NativeFieldInfoPtr_initialLogin;

		// Token: 0x040054D5 RID: 21717
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040054D6 RID: 21718
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x040054D7 RID: 21719
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x040054D8 RID: 21720
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x040054D9 RID: 21721
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x040054DA RID: 21722
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x0200022B RID: 555
	[ObfuscatedName("Account/AFKJPMCKHAP")]
	public sealed class ObjectNPrivateSealedTa1ObtAcUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060066DD RID: 26333 RVA: 0x0022D104 File Offset: 0x0022B304
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedTa1ObtAcUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1ObtAcUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedTa1ObtAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060066DE RID: 26334 RVA: 0x0022D150 File Offset: 0x0022B350
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240036, XrefRangeEnd = 240062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedTa1ObtAcUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060066DF RID: 26335 RVA: 0x0022D194 File Offset: 0x0022B394
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedTa1ObtAcUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1ObtAcUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "AFKJPMCKHAP");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1ObtAcUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedTa1ObtAcUnique.NativeFieldInfoPtr_t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1ObtAcUnique>.NativeClassPtr, "t");
			Account.ObjectNPrivateSealedTa1ObtAcUnique.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1ObtAcUnique>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedTa1ObtAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1ObtAcUnique>.NativeClassPtr, 100680191);
			Account.ObjectNPrivateSealedTa1ObtAcUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTa1ObtAcUnique>.NativeClassPtr, 100680192);
		}

		// Token: 0x060066E0 RID: 26336 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedTa1ObtAcUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001337 RID: 4919
		// (get) Token: 0x060066E1 RID: 26337 RVA: 0x0022D210 File Offset: 0x0022B410
		// (set) Token: 0x060066E2 RID: 26338 RVA: 0x0022D244 File Offset: 0x0022B444
		public unsafe Task<global::Il2CppSystem.Object> t
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTa1ObtAcUnique.NativeFieldInfoPtr_t);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<global::Il2CppSystem.Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTa1ObtAcUnique.NativeFieldInfoPtr_t), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001338 RID: 4920
		// (get) Token: 0x060066E3 RID: 26339 RVA: 0x0022D26C File Offset: 0x0022B46C
		// (set) Token: 0x060066E4 RID: 26340 RVA: 0x0022D2A0 File Offset: 0x0022B4A0
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTa1ObtAcUnique.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTa1ObtAcUnique.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040054DB RID: 21723
		private static readonly IntPtr NativeFieldInfoPtr_t;

		// Token: 0x040054DC RID: 21724
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x040054DD RID: 21725
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040054DE RID: 21726
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;
	}

	// Token: 0x0200022C RID: 556
	[ObfuscatedName("Account/<>c")]
	[Serializable]
	public sealed class ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060066E5 RID: 26341 RVA: 0x0022D2C8 File Offset: 0x0022B4C8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060066E6 RID: 26342 RVA: 0x0022D314 File Offset: 0x0022B514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeMethodInfoPtr_Method_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060066E7 RID: 26343 RVA: 0x0022D358 File Offset: 0x0022B558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240062, XrefRangeEnd = 240124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060066E8 RID: 26344 RVA: 0x0022D39C File Offset: 0x0022B59C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_Task_1_Object_0(Task<global::Il2CppSystem.Object> t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeMethodInfoPtr_Method_Internal_Void_Task_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060066E9 RID: 26345 RVA: 0x0022D3F8 File Offset: 0x0022B5F8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique()
		{
			Il2CppClassPointerStore<Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique>.NativeClassPtr);
			Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique>.NativeClassPtr, "<>9");
			Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeFieldInfoPtr___9__58_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique>.NativeClassPtr, "<>9__58_3");
			Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeFieldInfoPtr___9__58_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique>.NativeClassPtr, "<>9__58_2");
			Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeFieldInfoPtr___9__85_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique>.NativeClassPtr, "<>9__85_4");
			Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique>.NativeClassPtr, 100680193);
			Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeMethodInfoPtr_Method_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique>.NativeClassPtr, 100680194);
			Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique>.NativeClassPtr, 100680196);
			Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeMethodInfoPtr_Method_Internal_Void_Task_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique>.NativeClassPtr, 100680197);
		}

		// Token: 0x060066EA RID: 26346 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001339 RID: 4921
		// (get) Token: 0x060066EB RID: 26347 RVA: 0x0022D4C4 File Offset: 0x0022B6C4
		// (set) Token: 0x060066EC RID: 26348 RVA: 0x0022D4EF File Offset: 0x0022B6EF
		public unsafe static Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique __9
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700133A RID: 4922
		// (get) Token: 0x060066ED RID: 26349 RVA: 0x0022D504 File Offset: 0x0022B704
		// (set) Token: 0x060066EE RID: 26350 RVA: 0x0022D52F File Offset: 0x0022B72F
		public unsafe static UnityAction __9__58_3
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeFieldInfoPtr___9__58_3, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityAction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeFieldInfoPtr___9__58_3, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700133B RID: 4923
		// (get) Token: 0x060066EF RID: 26351 RVA: 0x0022D544 File Offset: 0x0022B744
		// (set) Token: 0x060066F0 RID: 26352 RVA: 0x0022D56F File Offset: 0x0022B76F
		public unsafe static Action __9__58_2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeFieldInfoPtr___9__58_2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeFieldInfoPtr___9__58_2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700133C RID: 4924
		// (get) Token: 0x060066F1 RID: 26353 RVA: 0x0022D584 File Offset: 0x0022B784
		// (set) Token: 0x060066F2 RID: 26354 RVA: 0x0022D5AF File Offset: 0x0022B7AF
		public unsafe static Action<Task<global::Il2CppSystem.Object>> __9__85_4
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeFieldInfoPtr___9__85_4, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Task<global::Il2CppSystem.Object>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Account.ObjectCompilerGeneratedNPrivateSealedObUnAc1AcTa1ObUnique.NativeFieldInfoPtr___9__85_4, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040054DF RID: 21727
		private static readonly IntPtr NativeFieldInfoPtr___9;

		// Token: 0x040054E0 RID: 21728
		private static readonly IntPtr NativeFieldInfoPtr___9__58_3;

		// Token: 0x040054E1 RID: 21729
		private static readonly IntPtr NativeFieldInfoPtr___9__58_2;

		// Token: 0x040054E2 RID: 21730
		private static readonly IntPtr NativeFieldInfoPtr___9__85_4;

		// Token: 0x040054E3 RID: 21731
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040054E4 RID: 21732
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_0;

		// Token: 0x040054E5 RID: 21733
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;

		// Token: 0x040054E6 RID: 21734
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_Task_1_Object_0;
	}

	// Token: 0x0200022D RID: 557
	[ObfuscatedName("Account/KNFONICIEKF")]
	public sealed class ObjectNPrivateSealedAcStempaStBoauUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060066F3 RID: 26355 RVA: 0x0022D5C4 File Offset: 0x0022B7C4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedAcStempaStBoauUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBoauUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060066F4 RID: 26356 RVA: 0x0022D610 File Offset: 0x0022B810
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240124, XrefRangeEnd = 240129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060066F5 RID: 26357 RVA: 0x0022D654 File Offset: 0x0022B854
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedAcStempaStBoauUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBoauUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "KNFONICIEKF");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBoauUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBoauUnique>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeFieldInfoPtr_emailInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBoauUnique>.NativeClassPtr, "emailInput");
			Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeFieldInfoPtr_passwordInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBoauUnique>.NativeClassPtr, "passwordInput");
			Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeFieldInfoPtr_automatedLogin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBoauUnique>.NativeClassPtr, "automatedLogin");
			Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBoauUnique>.NativeClassPtr, 100680198);
			Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStempaStBoauUnique>.NativeClassPtr, 100680199);
		}

		// Token: 0x060066F6 RID: 26358 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedAcStempaStBoauUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700133D RID: 4925
		// (get) Token: 0x060066F7 RID: 26359 RVA: 0x0022D6F8 File Offset: 0x0022B8F8
		// (set) Token: 0x060066F8 RID: 26360 RVA: 0x0022D72C File Offset: 0x0022B92C
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700133E RID: 4926
		// (get) Token: 0x060066F9 RID: 26361 RVA: 0x0022D754 File Offset: 0x0022B954
		// (set) Token: 0x060066FA RID: 26362 RVA: 0x0022D77D File Offset: 0x0022B97D
		public unsafe string emailInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeFieldInfoPtr_emailInput);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeFieldInfoPtr_emailInput), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700133F RID: 4927
		// (get) Token: 0x060066FB RID: 26363 RVA: 0x0022D7A4 File Offset: 0x0022B9A4
		// (set) Token: 0x060066FC RID: 26364 RVA: 0x0022D7CD File Offset: 0x0022B9CD
		public unsafe string passwordInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeFieldInfoPtr_passwordInput);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeFieldInfoPtr_passwordInput), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001340 RID: 4928
		// (get) Token: 0x060066FD RID: 26365 RVA: 0x0022D7F4 File Offset: 0x0022B9F4
		// (set) Token: 0x060066FE RID: 26366 RVA: 0x0022D81C File Offset: 0x0022BA1C
		public unsafe bool automatedLogin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeFieldInfoPtr_automatedLogin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStempaStBoauUnique.NativeFieldInfoPtr_automatedLogin)) = value;
			}
		}

		// Token: 0x040054E7 RID: 21735
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x040054E8 RID: 21736
		private static readonly IntPtr NativeFieldInfoPtr_emailInput;

		// Token: 0x040054E9 RID: 21737
		private static readonly IntPtr NativeFieldInfoPtr_passwordInput;

		// Token: 0x040054EA RID: 21738
		private static readonly IntPtr NativeFieldInfoPtr_automatedLogin;

		// Token: 0x040054EB RID: 21739
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040054EC RID: 21740
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;
	}

	// Token: 0x0200022E RID: 558
	[ObfuscatedName("Account/BLHHKKCEHFH")]
	public sealed class ObjectNPrivateSealedSitiAcSitiUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060066FF RID: 26367 RVA: 0x0022D840 File Offset: 0x0022BA40
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedSitiAcSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006700 RID: 26368 RVA: 0x0022D890 File Offset: 0x0022BA90
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedSitiAcSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006701 RID: 26369 RVA: 0x0022D8E0 File Offset: 0x0022BAE0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedSitiAcSitiUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcSitiUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedSitiAcSitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006702 RID: 26370 RVA: 0x0022D92C File Offset: 0x0022BB2C
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedSitiAcSitiUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcSitiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "BLHHKKCEHFH");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcSitiUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedSitiAcSitiUnique.NativeFieldInfoPtr_timeServerTimeWaitStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcSitiUnique>.NativeClassPtr, "timeServerTimeWaitStarted");
			Account.ObjectNPrivateSealedSitiAcSitiUnique.NativeFieldInfoPtr_timeWaitStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcSitiUnique>.NativeClassPtr, "timeWaitStarted");
			Account.ObjectNPrivateSealedSitiAcSitiUnique.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcSitiUnique>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedSitiAcSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcSitiUnique>.NativeClassPtr, 100680200);
			Account.ObjectNPrivateSealedSitiAcSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcSitiUnique>.NativeClassPtr, 100680201);
			Account.ObjectNPrivateSealedSitiAcSitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcSitiUnique>.NativeClassPtr, 100680202);
		}

		// Token: 0x06006703 RID: 26371 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedSitiAcSitiUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001341 RID: 4929
		// (get) Token: 0x06006704 RID: 26372 RVA: 0x0022D9D0 File Offset: 0x0022BBD0
		// (set) Token: 0x06006705 RID: 26373 RVA: 0x0022D9F8 File Offset: 0x0022BBF8
		public unsafe float timeServerTimeWaitStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedSitiAcSitiUnique.NativeFieldInfoPtr_timeServerTimeWaitStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedSitiAcSitiUnique.NativeFieldInfoPtr_timeServerTimeWaitStarted)) = value;
			}
		}

		// Token: 0x17001342 RID: 4930
		// (get) Token: 0x06006706 RID: 26374 RVA: 0x0022DA1C File Offset: 0x0022BC1C
		// (set) Token: 0x06006707 RID: 26375 RVA: 0x0022DA44 File Offset: 0x0022BC44
		public unsafe float timeWaitStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedSitiAcSitiUnique.NativeFieldInfoPtr_timeWaitStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedSitiAcSitiUnique.NativeFieldInfoPtr_timeWaitStarted)) = value;
			}
		}

		// Token: 0x17001343 RID: 4931
		// (get) Token: 0x06006708 RID: 26376 RVA: 0x0022DA68 File Offset: 0x0022BC68
		// (set) Token: 0x06006709 RID: 26377 RVA: 0x0022DA9C File Offset: 0x0022BC9C
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedSitiAcSitiUnique.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedSitiAcSitiUnique.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040054ED RID: 21741
		private static readonly IntPtr NativeFieldInfoPtr_timeServerTimeWaitStarted;

		// Token: 0x040054EE RID: 21742
		private static readonly IntPtr NativeFieldInfoPtr_timeWaitStarted;

		// Token: 0x040054EF RID: 21743
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x040054F0 RID: 21744
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;

		// Token: 0x040054F1 RID: 21745
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1;

		// Token: 0x040054F2 RID: 21746
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x0200022F RID: 559
	[ObfuscatedName("Account/LHPNEKFHCLF")]
	public sealed class ObjectNPrivateSealedTataVoKFBoUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600670A RID: 26378 RVA: 0x0022DAC4 File Offset: 0x0022BCC4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedTataVoKFBoUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTataVoKFBoUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedTataVoKFBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600670B RID: 26379 RVA: 0x0022DB10 File Offset: 0x0022BD10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240129, XrefRangeEnd = 240132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedTataVoKFBoUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600670C RID: 26380 RVA: 0x0022DB60 File Offset: 0x0022BD60
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedTataVoKFBoUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedTataVoKFBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "LHPNEKFHCLF");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTataVoKFBoUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedTataVoKFBoUnique.NativeFieldInfoPtr_task = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTataVoKFBoUnique>.NativeClassPtr, "task");
			Account.ObjectNPrivateSealedTataVoKFBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTataVoKFBoUnique>.NativeClassPtr, 100680203);
			Account.ObjectNPrivateSealedTataVoKFBoUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTataVoKFBoUnique>.NativeClassPtr, 100680204);
		}

		// Token: 0x0600670D RID: 26381 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedTataVoKFBoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001344 RID: 4932
		// (get) Token: 0x0600670E RID: 26382 RVA: 0x0022DBC8 File Offset: 0x0022BDC8
		// (set) Token: 0x0600670F RID: 26383 RVA: 0x0022DBFC File Offset: 0x0022BDFC
		public unsafe Task task
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTataVoKFBoUnique.NativeFieldInfoPtr_task);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTataVoKFBoUnique.NativeFieldInfoPtr_task), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040054F3 RID: 21747
		private static readonly IntPtr NativeFieldInfoPtr_task;

		// Token: 0x040054F4 RID: 21748
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040054F5 RID: 21749
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;
	}

	// Token: 0x02000230 RID: 560
	[ObfuscatedName("Account/CGCDDLPADNF")]
	public sealed class ObjectNPrivateSealedBoCaAcUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06006710 RID: 26384 RVA: 0x0022DC24 File Offset: 0x0022BE24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240132, XrefRangeEnd = 240145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_Task_1_Object_PDM_0(Task<global::Il2CppSystem.Object> t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedBoCaAcUnique.NativeMethodInfoPtr_Method_Internal_Void_Task_1_Object_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006711 RID: 26385 RVA: 0x0022DC80 File Offset: 0x0022BE80
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedBoCaAcUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006712 RID: 26386 RVA: 0x0022DCD0 File Offset: 0x0022BED0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedBoCaAcUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedBoCaAcUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedBoCaAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006713 RID: 26387 RVA: 0x0022DD1C File Offset: 0x0022BF1C
		[CallerCount(0)]
		public unsafe void Method_Internal_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedBoCaAcUnique.NativeMethodInfoPtr_Method_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006714 RID: 26388 RVA: 0x0022DD60 File Offset: 0x0022BF60
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedBoCaAcUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedBoCaAcUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "CGCDDLPADNF");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedBoCaAcUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedBoCaAcUnique.NativeFieldInfoPtr_CancelingSubscription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedBoCaAcUnique>.NativeClassPtr, "CancelingSubscription");
			Account.ObjectNPrivateSealedBoCaAcUnique.NativeFieldInfoPtr___9__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedBoCaAcUnique>.NativeClassPtr, "<>9__6");
			Account.ObjectNPrivateSealedBoCaAcUnique.NativeMethodInfoPtr_Method_Internal_Void_Task_1_Object_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedBoCaAcUnique>.NativeClassPtr, 100680205);
			Account.ObjectNPrivateSealedBoCaAcUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedBoCaAcUnique>.NativeClassPtr, 100680206);
			Account.ObjectNPrivateSealedBoCaAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedBoCaAcUnique>.NativeClassPtr, 100680207);
			Account.ObjectNPrivateSealedBoCaAcUnique.NativeMethodInfoPtr_Method_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedBoCaAcUnique>.NativeClassPtr, 100680208);
		}

		// Token: 0x06006715 RID: 26389 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedBoCaAcUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001345 RID: 4933
		// (get) Token: 0x06006716 RID: 26390 RVA: 0x0022DE04 File Offset: 0x0022C004
		// (set) Token: 0x06006717 RID: 26391 RVA: 0x0022DE2C File Offset: 0x0022C02C
		public unsafe bool CancelingSubscription
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedBoCaAcUnique.NativeFieldInfoPtr_CancelingSubscription);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedBoCaAcUnique.NativeFieldInfoPtr_CancelingSubscription)) = value;
			}
		}

		// Token: 0x17001346 RID: 4934
		// (get) Token: 0x06006718 RID: 26392 RVA: 0x0022DE50 File Offset: 0x0022C050
		// (set) Token: 0x06006719 RID: 26393 RVA: 0x0022DE84 File Offset: 0x0022C084
		public unsafe Action __9__6
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedBoCaAcUnique.NativeFieldInfoPtr___9__6);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedBoCaAcUnique.NativeFieldInfoPtr___9__6), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040054F6 RID: 21750
		private static readonly IntPtr NativeFieldInfoPtr_CancelingSubscription;

		// Token: 0x040054F7 RID: 21751
		private static readonly IntPtr NativeFieldInfoPtr___9__6;

		// Token: 0x040054F8 RID: 21752
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_Task_1_Object_PDM_0;

		// Token: 0x040054F9 RID: 21753
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;

		// Token: 0x040054FA RID: 21754
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040054FB RID: 21755
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_0;
	}

	// Token: 0x02000231 RID: 561
	[ObfuscatedName("Account/FNCOIOEKIHI")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600671A RID: 26394 RVA: 0x0022DEAC File Offset: 0x0022C0AC
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600671B RID: 26395 RVA: 0x0022DF0C File Offset: 0x0022C10C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600671C RID: 26396 RVA: 0x0022DF50 File Offset: 0x0022C150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240145, XrefRangeEnd = 240515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700134F RID: 4943
		// (get) Token: 0x0600671D RID: 26397 RVA: 0x0022DFA0 File Offset: 0x0022C1A0
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600671E RID: 26398 RVA: 0x0022DFF8 File Offset: 0x0022C1F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240515, XrefRangeEnd = 240521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001350 RID: 4944
		// (get) Token: 0x0600671F RID: 26399 RVA: 0x0022E03C File Offset: 0x0022C23C
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06006720 RID: 26400 RVA: 0x0022E094 File Offset: 0x0022C294
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "FNCOIOEKIHI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr, "<>1__state");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr, "<>2__current");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr_verifyInternet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr, "verifyInternet");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr, "<>8__1");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr___8__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr, "<>8__2");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr_openUpgradeWindow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr, "openUpgradeWindow");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr__shouldCheckForExpiration_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr, "<shouldCheckForExpiration>5__2");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr, 100680209);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr, 100680210);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr, 100680211);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr, 100680212);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr, 100680213);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique>.NativeClassPtr, 100680214);
		}

		// Token: 0x06006721 RID: 26401 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001347 RID: 4935
		// (get) Token: 0x06006722 RID: 26402 RVA: 0x0022E1D8 File Offset: 0x0022C3D8
		// (set) Token: 0x06006723 RID: 26403 RVA: 0x0022E200 File Offset: 0x0022C400
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17001348 RID: 4936
		// (get) Token: 0x06006724 RID: 26404 RVA: 0x0022E224 File Offset: 0x0022C424
		// (set) Token: 0x06006725 RID: 26405 RVA: 0x0022E258 File Offset: 0x0022C458
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001349 RID: 4937
		// (get) Token: 0x06006726 RID: 26406 RVA: 0x0022E280 File Offset: 0x0022C480
		// (set) Token: 0x06006727 RID: 26407 RVA: 0x0022E2B4 File Offset: 0x0022C4B4
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700134A RID: 4938
		// (get) Token: 0x06006728 RID: 26408 RVA: 0x0022E2DC File Offset: 0x0022C4DC
		// (set) Token: 0x06006729 RID: 26409 RVA: 0x0022E304 File Offset: 0x0022C504
		public unsafe bool verifyInternet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr_verifyInternet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr_verifyInternet)) = value;
			}
		}

		// Token: 0x1700134B RID: 4939
		// (get) Token: 0x0600672A RID: 26410 RVA: 0x0022E328 File Offset: 0x0022C528
		// (set) Token: 0x0600672B RID: 26411 RVA: 0x0022E35C File Offset: 0x0022C55C
		public unsafe Account.ObjectNPrivateSealedTataVoKFBoUnique __8__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr___8__1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account.ObjectNPrivateSealedTataVoKFBoUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700134C RID: 4940
		// (get) Token: 0x0600672C RID: 26412 RVA: 0x0022E384 File Offset: 0x0022C584
		// (set) Token: 0x0600672D RID: 26413 RVA: 0x0022E3B8 File Offset: 0x0022C5B8
		public unsafe Account.ObjectNPrivateSealedSitiAcSitiUnique __8__2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr___8__2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account.ObjectNPrivateSealedSitiAcSitiUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr___8__2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700134D RID: 4941
		// (get) Token: 0x0600672E RID: 26414 RVA: 0x0022E3E0 File Offset: 0x0022C5E0
		// (set) Token: 0x0600672F RID: 26415 RVA: 0x0022E408 File Offset: 0x0022C608
		public unsafe bool openUpgradeWindow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr_openUpgradeWindow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr_openUpgradeWindow)) = value;
			}
		}

		// Token: 0x1700134E RID: 4942
		// (get) Token: 0x06006730 RID: 26416 RVA: 0x0022E42C File Offset: 0x0022C62C
		// (set) Token: 0x06006731 RID: 26417 RVA: 0x0022E454 File Offset: 0x0022C654
		public unsafe bool _shouldCheckForExpiration_5__2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr__shouldCheckForExpiration_5__2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoveopObBoObBoUnique.NativeFieldInfoPtr__shouldCheckForExpiration_5__2)) = value;
			}
		}

		// Token: 0x040054FC RID: 21756
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040054FD RID: 21757
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x040054FE RID: 21758
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x040054FF RID: 21759
		private static readonly IntPtr NativeFieldInfoPtr_verifyInternet;

		// Token: 0x04005500 RID: 21760
		private static readonly IntPtr NativeFieldInfoPtr___8__1;

		// Token: 0x04005501 RID: 21761
		private static readonly IntPtr NativeFieldInfoPtr___8__2;

		// Token: 0x04005502 RID: 21762
		private static readonly IntPtr NativeFieldInfoPtr_openUpgradeWindow;

		// Token: 0x04005503 RID: 21763
		private static readonly IntPtr NativeFieldInfoPtr__shouldCheckForExpiration_5__2;

		// Token: 0x04005504 RID: 21764
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04005505 RID: 21765
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005506 RID: 21766
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04005507 RID: 21767
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04005508 RID: 21768
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005509 RID: 21769
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x02000232 RID: 562
	[ObfuscatedName("Account/KABAHLPCMEJ")]
	public sealed class ObjectNPrivateSealedSitiUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06006732 RID: 26418 RVA: 0x0022E478 File Offset: 0x0022C678
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedSitiUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedSitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006733 RID: 26419 RVA: 0x0022E4C4 File Offset: 0x0022C6C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240521, XrefRangeEnd = 240525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006734 RID: 26420 RVA: 0x0022E514 File Offset: 0x0022C714
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedSitiUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "KABAHLPCMEJ");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedSitiUnique.NativeFieldInfoPtr_timeWaitStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiUnique>.NativeClassPtr, "timeWaitStarted");
			Account.ObjectNPrivateSealedSitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiUnique>.NativeClassPtr, 100680215);
			Account.ObjectNPrivateSealedSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiUnique>.NativeClassPtr, 100680216);
		}

		// Token: 0x06006735 RID: 26421 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedSitiUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001351 RID: 4945
		// (get) Token: 0x06006736 RID: 26422 RVA: 0x0022E57C File Offset: 0x0022C77C
		// (set) Token: 0x06006737 RID: 26423 RVA: 0x0022E5A4 File Offset: 0x0022C7A4
		public unsafe float timeWaitStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedSitiUnique.NativeFieldInfoPtr_timeWaitStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedSitiUnique.NativeFieldInfoPtr_timeWaitStarted)) = value;
			}
		}

		// Token: 0x0400550A RID: 21770
		private static readonly IntPtr NativeFieldInfoPtr_timeWaitStarted;

		// Token: 0x0400550B RID: 21771
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400550C RID: 21772
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;
	}

	// Token: 0x02000233 RID: 563
	[ObfuscatedName("Account/NKEEJAGKMOH")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0 : global::Il2CppSystem.Object
	{
		// Token: 0x06006738 RID: 26424 RVA: 0x0022E5C8 File Offset: 0x0022C7C8
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006739 RID: 26425 RVA: 0x0022E628 File Offset: 0x0022C828
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600673A RID: 26426 RVA: 0x0022E66C File Offset: 0x0022C86C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240525, XrefRangeEnd = 240535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001355 RID: 4949
		// (get) Token: 0x0600673B RID: 26427 RVA: 0x0022E6BC File Offset: 0x0022C8BC
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600673C RID: 26428 RVA: 0x0022E714 File Offset: 0x0022C914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240535, XrefRangeEnd = 240541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001356 RID: 4950
		// (get) Token: 0x0600673D RID: 26429 RVA: 0x0022E758 File Offset: 0x0022C958
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600673E RID: 26430 RVA: 0x0022E7B0 File Offset: 0x0022C9B0
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "NKEEJAGKMOH");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0>.NativeClassPtr);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0>.NativeClassPtr, "<>1__state");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0>.NativeClassPtr, "<>2__current");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0>.NativeClassPtr, 100680217);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0>.NativeClassPtr, 100680218);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0>.NativeClassPtr, 100680219);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0>.NativeClassPtr, 100680220);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0>.NativeClassPtr, 100680221);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0>.NativeClassPtr, 100680222);
		}

		// Token: 0x0600673F RID: 26431 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001352 RID: 4946
		// (get) Token: 0x06006740 RID: 26432 RVA: 0x0022E890 File Offset: 0x0022CA90
		// (set) Token: 0x06006741 RID: 26433 RVA: 0x0022E8B8 File Offset: 0x0022CAB8
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17001353 RID: 4947
		// (get) Token: 0x06006742 RID: 26434 RVA: 0x0022E8DC File Offset: 0x0022CADC
		// (set) Token: 0x06006743 RID: 26435 RVA: 0x0022E910 File Offset: 0x0022CB10
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001354 RID: 4948
		// (get) Token: 0x06006744 RID: 26436 RVA: 0x0022E938 File Offset: 0x0022CB38
		// (set) Token: 0x06006745 RID: 26437 RVA: 0x0022E96C File Offset: 0x0022CB6C
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb0.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400550D RID: 21773
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400550E RID: 21774
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x0400550F RID: 21775
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x04005510 RID: 21776
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04005511 RID: 21777
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005512 RID: 21778
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04005513 RID: 21779
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04005514 RID: 21780
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005515 RID: 21781
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x02000234 RID: 564
	[ObfuscatedName("Account/OHKFCPMIPED")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1 : global::Il2CppSystem.Object
	{
		// Token: 0x06006746 RID: 26438 RVA: 0x0022E994 File Offset: 0x0022CB94
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006747 RID: 26439 RVA: 0x0022E9F4 File Offset: 0x0022CBF4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006748 RID: 26440 RVA: 0x0022EA38 File Offset: 0x0022CC38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240541, XrefRangeEnd = 240553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700135A RID: 4954
		// (get) Token: 0x06006749 RID: 26441 RVA: 0x0022EA88 File Offset: 0x0022CC88
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600674A RID: 26442 RVA: 0x0022EAE0 File Offset: 0x0022CCE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240553, XrefRangeEnd = 240559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700135B RID: 4955
		// (get) Token: 0x0600674B RID: 26443 RVA: 0x0022EB24 File Offset: 0x0022CD24
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600674C RID: 26444 RVA: 0x0022EB7C File Offset: 0x0022CD7C
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "OHKFCPMIPED");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1>.NativeClassPtr);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1>.NativeClassPtr, "<>1__state");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1>.NativeClassPtr, "<>2__current");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1>.NativeClassPtr, 100680223);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1>.NativeClassPtr, 100680224);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1>.NativeClassPtr, 100680225);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1>.NativeClassPtr, 100680226);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1>.NativeClassPtr, 100680227);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1>.NativeClassPtr, 100680228);
		}

		// Token: 0x0600674D RID: 26445 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001357 RID: 4951
		// (get) Token: 0x0600674E RID: 26446 RVA: 0x0022EC5C File Offset: 0x0022CE5C
		// (set) Token: 0x0600674F RID: 26447 RVA: 0x0022EC84 File Offset: 0x0022CE84
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17001358 RID: 4952
		// (get) Token: 0x06006750 RID: 26448 RVA: 0x0022ECA8 File Offset: 0x0022CEA8
		// (set) Token: 0x06006751 RID: 26449 RVA: 0x0022ECDC File Offset: 0x0022CEDC
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001359 RID: 4953
		// (get) Token: 0x06006752 RID: 26450 RVA: 0x0022ED04 File Offset: 0x0022CF04
		// (set) Token: 0x06006753 RID: 26451 RVA: 0x0022ED38 File Offset: 0x0022CF38
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb1.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005516 RID: 21782
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04005517 RID: 21783
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04005518 RID: 21784
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x04005519 RID: 21785
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400551A RID: 21786
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400551B RID: 21787
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400551C RID: 21788
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400551D RID: 21789
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400551E RID: 21790
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x02000235 RID: 565
	[ObfuscatedName("Account/MEGOFLMKDDE")]
	public sealed class ObjectNPrivateSealedSitiAcUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06006754 RID: 26452 RVA: 0x0022ED60 File Offset: 0x0022CF60
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedSitiAcUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedSitiAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006755 RID: 26453 RVA: 0x0022EDAC File Offset: 0x0022CFAC
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedSitiAcUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006756 RID: 26454 RVA: 0x0022EDFC File Offset: 0x0022CFFC
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedSitiAcUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "MEGOFLMKDDE");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedSitiAcUnique.NativeFieldInfoPtr_timeWaitStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcUnique>.NativeClassPtr, "timeWaitStarted");
			Account.ObjectNPrivateSealedSitiAcUnique.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcUnique>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedSitiAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcUnique>.NativeClassPtr, 100680229);
			Account.ObjectNPrivateSealedSitiAcUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedSitiAcUnique>.NativeClassPtr, 100680230);
		}

		// Token: 0x06006757 RID: 26455 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedSitiAcUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700135C RID: 4956
		// (get) Token: 0x06006758 RID: 26456 RVA: 0x0022EE78 File Offset: 0x0022D078
		// (set) Token: 0x06006759 RID: 26457 RVA: 0x0022EEA0 File Offset: 0x0022D0A0
		public unsafe float timeWaitStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedSitiAcUnique.NativeFieldInfoPtr_timeWaitStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedSitiAcUnique.NativeFieldInfoPtr_timeWaitStarted)) = value;
			}
		}

		// Token: 0x1700135D RID: 4957
		// (get) Token: 0x0600675A RID: 26458 RVA: 0x0022EEC4 File Offset: 0x0022D0C4
		// (set) Token: 0x0600675B RID: 26459 RVA: 0x0022EEF8 File Offset: 0x0022D0F8
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedSitiAcUnique.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedSitiAcUnique.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400551F RID: 21791
		private static readonly IntPtr NativeFieldInfoPtr_timeWaitStarted;

		// Token: 0x04005520 RID: 21792
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x04005521 RID: 21793
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04005522 RID: 21794
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;
	}

	// Token: 0x02000236 RID: 566
	[ObfuscatedName("Account/BBIBOLIJLJJ")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600675C RID: 26460 RVA: 0x0022EF20 File Offset: 0x0022D120
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600675D RID: 26461 RVA: 0x0022EF80 File Offset: 0x0022D180
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600675E RID: 26462 RVA: 0x0022EFC4 File Offset: 0x0022D1C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240559, XrefRangeEnd = 240726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x0600675F RID: 26463 RVA: 0x0022F014 File Offset: 0x0022D214
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06006760 RID: 26464 RVA: 0x0022F06C File Offset: 0x0022D26C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240726, XrefRangeEnd = 240732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x06006761 RID: 26465 RVA: 0x0022F0B0 File Offset: 0x0022D2B0
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06006762 RID: 26466 RVA: 0x0022F108 File Offset: 0x0022D308
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "BBIBOLIJLJJ");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique>.NativeClassPtr, "<>1__state");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique>.NativeClassPtr, "<>2__current");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique>.NativeClassPtr, "<>8__1");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeFieldInfoPtr__wasActive_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique>.NativeClassPtr, "<wasActive>5__2");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique>.NativeClassPtr, 100680231);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique>.NativeClassPtr, 100680232);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique>.NativeClassPtr, 100680233);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique>.NativeClassPtr, 100680234);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique>.NativeClassPtr, 100680235);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique>.NativeClassPtr, 100680236);
		}

		// Token: 0x06006763 RID: 26467 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700135E RID: 4958
		// (get) Token: 0x06006764 RID: 26468 RVA: 0x0022F210 File Offset: 0x0022D410
		// (set) Token: 0x06006765 RID: 26469 RVA: 0x0022F238 File Offset: 0x0022D438
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700135F RID: 4959
		// (get) Token: 0x06006766 RID: 26470 RVA: 0x0022F25C File Offset: 0x0022D45C
		// (set) Token: 0x06006767 RID: 26471 RVA: 0x0022F290 File Offset: 0x0022D490
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001360 RID: 4960
		// (get) Token: 0x06006768 RID: 26472 RVA: 0x0022F2B8 File Offset: 0x0022D4B8
		// (set) Token: 0x06006769 RID: 26473 RVA: 0x0022F2EC File Offset: 0x0022D4EC
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001361 RID: 4961
		// (get) Token: 0x0600676A RID: 26474 RVA: 0x0022F314 File Offset: 0x0022D514
		// (set) Token: 0x0600676B RID: 26475 RVA: 0x0022F348 File Offset: 0x0022D548
		public unsafe Account.ObjectNPrivateSealedSitiAcUnique __8__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeFieldInfoPtr___8__1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account.ObjectNPrivateSealedSitiAcUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001362 RID: 4962
		// (get) Token: 0x0600676C RID: 26476 RVA: 0x0022F370 File Offset: 0x0022D570
		// (set) Token: 0x0600676D RID: 26477 RVA: 0x0022F398 File Offset: 0x0022D598
		public unsafe bool _wasActive_5__2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeFieldInfoPtr__wasActive_5__2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcBoObObObUnique.NativeFieldInfoPtr__wasActive_5__2)) = value;
			}
		}

		// Token: 0x04005523 RID: 21795
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04005524 RID: 21796
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04005525 RID: 21797
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x04005526 RID: 21798
		private static readonly IntPtr NativeFieldInfoPtr___8__1;

		// Token: 0x04005527 RID: 21799
		private static readonly IntPtr NativeFieldInfoPtr__wasActive_5__2;

		// Token: 0x04005528 RID: 21800
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04005529 RID: 21801
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400552A RID: 21802
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400552B RID: 21803
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400552C RID: 21804
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400552D RID: 21805
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x02000237 RID: 567
	[ObfuscatedName("Account/LPMODMPOFEL")]
	public sealed class ObjectNPrivateSealedAcStidUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600676E RID: 26478 RVA: 0x0022F3BC File Offset: 0x0022D5BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240732, XrefRangeEnd = 240736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStidUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600676F RID: 26479 RVA: 0x0022F400 File Offset: 0x0022D600
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedAcStidUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStidUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStidUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006770 RID: 26480 RVA: 0x0022F44C File Offset: 0x0022D64C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240736, XrefRangeEnd = 240738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcStidUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006771 RID: 26481 RVA: 0x0022F490 File Offset: 0x0022D690
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedAcStidUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStidUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "LPMODMPOFEL");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStidUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedAcStidUnique.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStidUnique>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedAcStidUnique.NativeFieldInfoPtr_identifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStidUnique>.NativeClassPtr, "identifier");
			Account.ObjectNPrivateSealedAcStidUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStidUnique>.NativeClassPtr, 100680237);
			Account.ObjectNPrivateSealedAcStidUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStidUnique>.NativeClassPtr, 100680238);
			Account.ObjectNPrivateSealedAcStidUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcStidUnique>.NativeClassPtr, 100680239);
		}

		// Token: 0x06006772 RID: 26482 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedAcStidUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001365 RID: 4965
		// (get) Token: 0x06006773 RID: 26483 RVA: 0x0022F520 File Offset: 0x0022D720
		// (set) Token: 0x06006774 RID: 26484 RVA: 0x0022F554 File Offset: 0x0022D754
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStidUnique.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStidUnique.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x06006775 RID: 26485 RVA: 0x0022F57C File Offset: 0x0022D77C
		// (set) Token: 0x06006776 RID: 26486 RVA: 0x0022F5A5 File Offset: 0x0022D7A5
		public unsafe string identifier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStidUnique.NativeFieldInfoPtr_identifier);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcStidUnique.NativeFieldInfoPtr_identifier), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400552E RID: 21806
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x0400552F RID: 21807
		private static readonly IntPtr NativeFieldInfoPtr_identifier;

		// Token: 0x04005530 RID: 21808
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;

		// Token: 0x04005531 RID: 21809
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04005532 RID: 21810
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_1;
	}

	// Token: 0x02000238 RID: 568
	[ObfuscatedName("Account/KHADGLCFPHE")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06006777 RID: 26487 RVA: 0x0022F5CC File Offset: 0x0022D7CC
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006778 RID: 26488 RVA: 0x0022F62C File Offset: 0x0022D82C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006779 RID: 26489 RVA: 0x0022F670 File Offset: 0x0022D870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240738, XrefRangeEnd = 240773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x0600677A RID: 26490 RVA: 0x0022F6C0 File Offset: 0x0022D8C0
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600677B RID: 26491 RVA: 0x0022F718 File Offset: 0x0022D918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240773, XrefRangeEnd = 240779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x0600677C RID: 26492 RVA: 0x0022F75C File Offset: 0x0022D95C
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600677D RID: 26493 RVA: 0x0022F7B4 File Offset: 0x0022D9B4
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "KHADGLCFPHE");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique>.NativeClassPtr, "<>1__state");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique>.NativeClassPtr, "<>2__current");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeFieldInfoPtr_identifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique>.NativeClassPtr, "identifier");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeFieldInfoPtr_signOut = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique>.NativeClassPtr, "signOut");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique>.NativeClassPtr, 100680240);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique>.NativeClassPtr, 100680241);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique>.NativeClassPtr, 100680242);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique>.NativeClassPtr, 100680243);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique>.NativeClassPtr, 100680244);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique>.NativeClassPtr, 100680245);
		}

		// Token: 0x0600677E RID: 26494 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x0600677F RID: 26495 RVA: 0x0022F8BC File Offset: 0x0022DABC
		// (set) Token: 0x06006780 RID: 26496 RVA: 0x0022F8E4 File Offset: 0x0022DAE4
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17001368 RID: 4968
		// (get) Token: 0x06006781 RID: 26497 RVA: 0x0022F908 File Offset: 0x0022DB08
		// (set) Token: 0x06006782 RID: 26498 RVA: 0x0022F93C File Offset: 0x0022DB3C
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x06006783 RID: 26499 RVA: 0x0022F964 File Offset: 0x0022DB64
		// (set) Token: 0x06006784 RID: 26500 RVA: 0x0022F998 File Offset: 0x0022DB98
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700136A RID: 4970
		// (get) Token: 0x06006785 RID: 26501 RVA: 0x0022F9C0 File Offset: 0x0022DBC0
		// (set) Token: 0x06006786 RID: 26502 RVA: 0x0022F9E9 File Offset: 0x0022DBE9
		public unsafe string identifier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeFieldInfoPtr_identifier);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeFieldInfoPtr_identifier), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x06006787 RID: 26503 RVA: 0x0022FA10 File Offset: 0x0022DC10
		// (set) Token: 0x06006788 RID: 26504 RVA: 0x0022FA38 File Offset: 0x0022DC38
		public unsafe bool signOut
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeFieldInfoPtr_signOut);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStidBosiObObUnique.NativeFieldInfoPtr_signOut)) = value;
			}
		}

		// Token: 0x04005533 RID: 21811
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04005534 RID: 21812
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04005535 RID: 21813
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x04005536 RID: 21814
		private static readonly IntPtr NativeFieldInfoPtr_identifier;

		// Token: 0x04005537 RID: 21815
		private static readonly IntPtr NativeFieldInfoPtr_signOut;

		// Token: 0x04005538 RID: 21816
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04005539 RID: 21817
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400553A RID: 21818
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400553B RID: 21819
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400553C RID: 21820
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400553D RID: 21821
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x02000239 RID: 569
	[ObfuscatedName("Account/NNCKMNKJEHJ")]
	public sealed class ObjectNPrivateSealedTataCFBoVoUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06006789 RID: 26505 RVA: 0x0022FA5C File Offset: 0x0022DC5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedTataCFBoVoUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600678A RID: 26506 RVA: 0x0022FAAC File Offset: 0x0022DCAC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedTataCFBoVoUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTataCFBoVoUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedTataCFBoVoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600678B RID: 26507 RVA: 0x0022FAF8 File Offset: 0x0022DCF8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedTataCFBoVoUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedTataCFBoVoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "NNCKMNKJEHJ");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTataCFBoVoUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedTataCFBoVoUnique.NativeFieldInfoPtr_task = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTataCFBoVoUnique>.NativeClassPtr, "task");
			Account.ObjectNPrivateSealedTataCFBoVoUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTataCFBoVoUnique>.NativeClassPtr, 100680246);
			Account.ObjectNPrivateSealedTataCFBoVoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedTataCFBoVoUnique>.NativeClassPtr, 100680247);
		}

		// Token: 0x0600678C RID: 26508 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedTataCFBoVoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x0600678D RID: 26509 RVA: 0x0022FB60 File Offset: 0x0022DD60
		// (set) Token: 0x0600678E RID: 26510 RVA: 0x0022FB94 File Offset: 0x0022DD94
		public unsafe Task task
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTataCFBoVoUnique.NativeFieldInfoPtr_task);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedTataCFBoVoUnique.NativeFieldInfoPtr_task), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400553E RID: 21822
		private static readonly IntPtr NativeFieldInfoPtr_task;

		// Token: 0x0400553F RID: 21823
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;

		// Token: 0x04005540 RID: 21824
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x0200023A RID: 570
	[ObfuscatedName("Account/KLCNAEPLIPI")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2 : global::Il2CppSystem.Object
	{
		// Token: 0x0600678F RID: 26511 RVA: 0x0022FBBC File Offset: 0x0022DDBC
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06006790 RID: 26512 RVA: 0x0022FC1C File Offset: 0x0022DE1C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006791 RID: 26513 RVA: 0x0022FC60 File Offset: 0x0022DE60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240779, XrefRangeEnd = 240816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001373 RID: 4979
		// (get) Token: 0x06006792 RID: 26514 RVA: 0x0022FCB0 File Offset: 0x0022DEB0
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06006793 RID: 26515 RVA: 0x0022FD08 File Offset: 0x0022DF08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240816, XrefRangeEnd = 240822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001374 RID: 4980
		// (get) Token: 0x06006794 RID: 26516 RVA: 0x0022FD4C File Offset: 0x0022DF4C
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06006795 RID: 26517 RVA: 0x0022FDA4 File Offset: 0x0022DFA4
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "KLCNAEPLIPI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2>.NativeClassPtr);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2>.NativeClassPtr, "<>1__state");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2>.NativeClassPtr, "<>2__current");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2>.NativeClassPtr, "<>8__1");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2>.NativeClassPtr, 100680248);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2>.NativeClassPtr, 100680249);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2>.NativeClassPtr, 100680250);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2>.NativeClassPtr, 100680251);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2>.NativeClassPtr, 100680252);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2>.NativeClassPtr, 100680253);
		}

		// Token: 0x06006796 RID: 26518 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x06006797 RID: 26519 RVA: 0x0022FE98 File Offset: 0x0022E098
		// (set) Token: 0x06006798 RID: 26520 RVA: 0x0022FEC0 File Offset: 0x0022E0C0
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x06006799 RID: 26521 RVA: 0x0022FEE4 File Offset: 0x0022E0E4
		// (set) Token: 0x0600679A RID: 26522 RVA: 0x0022FF18 File Offset: 0x0022E118
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001371 RID: 4977
		// (get) Token: 0x0600679B RID: 26523 RVA: 0x0022FF40 File Offset: 0x0022E140
		// (set) Token: 0x0600679C RID: 26524 RVA: 0x0022FF74 File Offset: 0x0022E174
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001372 RID: 4978
		// (get) Token: 0x0600679D RID: 26525 RVA: 0x0022FF9C File Offset: 0x0022E19C
		// (set) Token: 0x0600679E RID: 26526 RVA: 0x0022FFD0 File Offset: 0x0022E1D0
		public unsafe Account.ObjectNPrivateSealedTataCFBoVoUnique __8__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeFieldInfoPtr___8__1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account.ObjectNPrivateSealedTataCFBoVoUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcVoObMoInVoBoOb2.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005541 RID: 21825
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04005542 RID: 21826
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04005543 RID: 21827
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x04005544 RID: 21828
		private static readonly IntPtr NativeFieldInfoPtr___8__1;

		// Token: 0x04005545 RID: 21829
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04005546 RID: 21830
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005547 RID: 21831
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04005548 RID: 21832
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04005549 RID: 21833
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400554A RID: 21834
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x0200023B RID: 571
	[ObfuscatedName("Account/NMGBOJDCFMH")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600679F RID: 26527 RVA: 0x0022FFF8 File Offset: 0x0022E1F8
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060067A0 RID: 26528 RVA: 0x00230058 File Offset: 0x0022E258
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060067A1 RID: 26529 RVA: 0x0023009C File Offset: 0x0022E29C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240822, XrefRangeEnd = 240884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700137C RID: 4988
		// (get) Token: 0x060067A2 RID: 26530 RVA: 0x002300EC File Offset: 0x0022E2EC
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060067A3 RID: 26531 RVA: 0x00230144 File Offset: 0x0022E344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240884, XrefRangeEnd = 240890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700137D RID: 4989
		// (get) Token: 0x060067A4 RID: 26532 RVA: 0x00230188 File Offset: 0x0022E388
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060067A5 RID: 26533 RVA: 0x002301E0 File Offset: 0x0022E3E0
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "NMGBOJDCFMH");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr, "<>1__state");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr, "<>2__current");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_productID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr, "productID");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_receipt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr, "receipt");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_product = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr, "product");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_transactionID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr, "transactionID");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr, 100680254);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr, 100680255);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr, 100680256);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr, 100680257);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr, 100680258);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique>.NativeClassPtr, 100680259);
		}

		// Token: 0x060067A6 RID: 26534 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001375 RID: 4981
		// (get) Token: 0x060067A7 RID: 26535 RVA: 0x00230310 File Offset: 0x0022E510
		// (set) Token: 0x060067A8 RID: 26536 RVA: 0x00230338 File Offset: 0x0022E538
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17001376 RID: 4982
		// (get) Token: 0x060067A9 RID: 26537 RVA: 0x0023035C File Offset: 0x0022E55C
		// (set) Token: 0x060067AA RID: 26538 RVA: 0x00230390 File Offset: 0x0022E590
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001377 RID: 4983
		// (get) Token: 0x060067AB RID: 26539 RVA: 0x002303B8 File Offset: 0x0022E5B8
		// (set) Token: 0x060067AC RID: 26540 RVA: 0x002303EC File Offset: 0x0022E5EC
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001378 RID: 4984
		// (get) Token: 0x060067AD RID: 26541 RVA: 0x00230414 File Offset: 0x0022E614
		// (set) Token: 0x060067AE RID: 26542 RVA: 0x0023043D File Offset: 0x0022E63D
		public unsafe string productID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_productID);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_productID), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001379 RID: 4985
		// (get) Token: 0x060067AF RID: 26543 RVA: 0x00230464 File Offset: 0x0022E664
		// (set) Token: 0x060067B0 RID: 26544 RVA: 0x0023048D File Offset: 0x0022E68D
		public unsafe string receipt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_receipt);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_receipt), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700137A RID: 4986
		// (get) Token: 0x060067B1 RID: 26545 RVA: 0x002304B4 File Offset: 0x0022E6B4
		// (set) Token: 0x060067B2 RID: 26546 RVA: 0x002304E8 File Offset: 0x0022E6E8
		public unsafe Product product
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_product);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Product>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_product), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700137B RID: 4987
		// (get) Token: 0x060067B3 RID: 26547 RVA: 0x00230510 File Offset: 0x0022E710
		// (set) Token: 0x060067B4 RID: 26548 RVA: 0x00230539 File Offset: 0x0022E739
		public unsafe string transactionID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_transactionID);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcStprreStPrtrprUnique.NativeFieldInfoPtr_transactionID), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400554B RID: 21835
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400554C RID: 21836
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x0400554D RID: 21837
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x0400554E RID: 21838
		private static readonly IntPtr NativeFieldInfoPtr_productID;

		// Token: 0x0400554F RID: 21839
		private static readonly IntPtr NativeFieldInfoPtr_receipt;

		// Token: 0x04005550 RID: 21840
		private static readonly IntPtr NativeFieldInfoPtr_product;

		// Token: 0x04005551 RID: 21841
		private static readonly IntPtr NativeFieldInfoPtr_transactionID;

		// Token: 0x04005552 RID: 21842
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04005553 RID: 21843
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005554 RID: 21844
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04005555 RID: 21845
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04005556 RID: 21846
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04005557 RID: 21847
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x0200023C RID: 572
	[ObfuscatedName("Account/FDJKIMKGBPC")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060067B5 RID: 26549 RVA: 0x00230560 File Offset: 0x0022E760
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060067B6 RID: 26550 RVA: 0x002305C0 File Offset: 0x0022E7C0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060067B7 RID: 26551 RVA: 0x00230604 File Offset: 0x0022E804
		[CallerCount(0)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001380 RID: 4992
		// (get) Token: 0x060067B8 RID: 26552 RVA: 0x00230654 File Offset: 0x0022E854
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060067B9 RID: 26553 RVA: 0x002306AC File Offset: 0x0022E8AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240890, XrefRangeEnd = 240896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001381 RID: 4993
		// (get) Token: 0x060067BA RID: 26554 RVA: 0x002306F0 File Offset: 0x0022E8F0
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060067BB RID: 26555 RVA: 0x00230748 File Offset: 0x0022E948
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "FDJKIMKGBPC");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique>.NativeClassPtr, "<>1__state");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique>.NativeClassPtr, "<>2__current");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique>.NativeClassPtr, 100680260);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique>.NativeClassPtr, 100680261);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique>.NativeClassPtr, 100680262);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique>.NativeClassPtr, 100680263);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique>.NativeClassPtr, 100680264);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique>.NativeClassPtr, 100680265);
		}

		// Token: 0x060067BC RID: 26556 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700137E RID: 4990
		// (get) Token: 0x060067BD RID: 26557 RVA: 0x00230814 File Offset: 0x0022EA14
		// (set) Token: 0x060067BE RID: 26558 RVA: 0x0023083C File Offset: 0x0022EA3C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700137F RID: 4991
		// (get) Token: 0x060067BF RID: 26559 RVA: 0x00230860 File Offset: 0x0022EA60
		// (set) Token: 0x060067C0 RID: 26560 RVA: 0x00230894 File Offset: 0x0022EA94
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005558 RID: 21848
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04005559 RID: 21849
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x0400555A RID: 21850
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400555B RID: 21851
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400555C RID: 21852
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400555D RID: 21853
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400555E RID: 21854
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400555F RID: 21855
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x0200023D RID: 573
	[ObfuscatedName("Account/GFDKNBCAPNH")]
	public sealed class ObjectNPrivateSealedAcSitiUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060067C1 RID: 26561 RVA: 0x002308BC File Offset: 0x0022EABC
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060067C2 RID: 26562 RVA: 0x0023090C File Offset: 0x0022EB0C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedAcSitiUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcSitiUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcSitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060067C3 RID: 26563 RVA: 0x00230958 File Offset: 0x0022EB58
		[CallerCount(0)]
		public unsafe bool Method_Internal_Boolean_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedAcSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060067C4 RID: 26564 RVA: 0x002309A8 File Offset: 0x0022EBA8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedAcSitiUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcSitiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "GFDKNBCAPNH");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcSitiUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedAcSitiUnique.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcSitiUnique>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedAcSitiUnique.NativeFieldInfoPtr_timeWaitStarted2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcSitiUnique>.NativeClassPtr, "timeWaitStarted2");
			Account.ObjectNPrivateSealedAcSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcSitiUnique>.NativeClassPtr, 100680266);
			Account.ObjectNPrivateSealedAcSitiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcSitiUnique>.NativeClassPtr, 100680267);
			Account.ObjectNPrivateSealedAcSitiUnique.NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedAcSitiUnique>.NativeClassPtr, 100680268);
		}

		// Token: 0x060067C5 RID: 26565 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedAcSitiUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001382 RID: 4994
		// (get) Token: 0x060067C6 RID: 26566 RVA: 0x00230A38 File Offset: 0x0022EC38
		// (set) Token: 0x060067C7 RID: 26567 RVA: 0x00230A6C File Offset: 0x0022EC6C
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcSitiUnique.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcSitiUnique.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001383 RID: 4995
		// (get) Token: 0x060067C8 RID: 26568 RVA: 0x00230A94 File Offset: 0x0022EC94
		// (set) Token: 0x060067C9 RID: 26569 RVA: 0x00230ABC File Offset: 0x0022ECBC
		public unsafe float timeWaitStarted2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcSitiUnique.NativeFieldInfoPtr_timeWaitStarted2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedAcSitiUnique.NativeFieldInfoPtr_timeWaitStarted2)) = value;
			}
		}

		// Token: 0x04005560 RID: 21856
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x04005561 RID: 21857
		private static readonly IntPtr NativeFieldInfoPtr_timeWaitStarted2;

		// Token: 0x04005562 RID: 21858
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_0;

		// Token: 0x04005563 RID: 21859
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04005564 RID: 21860
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Boolean_PDM_1;
	}

	// Token: 0x0200023E RID: 574
	[ObfuscatedName("Account/LHNNLMNBDAA")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060067CA RID: 26570 RVA: 0x00230AE0 File Offset: 0x0022ECE0
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060067CB RID: 26571 RVA: 0x00230B40 File Offset: 0x0022ED40
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060067CC RID: 26572 RVA: 0x00230B84 File Offset: 0x0022ED84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240896, XrefRangeEnd = 240918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001388 RID: 5000
		// (get) Token: 0x060067CD RID: 26573 RVA: 0x00230BD4 File Offset: 0x0022EDD4
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060067CE RID: 26574 RVA: 0x00230C2C File Offset: 0x0022EE2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 240918, XrefRangeEnd = 240924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001389 RID: 5001
		// (get) Token: 0x060067CF RID: 26575 RVA: 0x00230C70 File Offset: 0x0022EE70
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x060067D0 RID: 26576 RVA: 0x00230CC8 File Offset: 0x0022EEC8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique()
		{
			Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Account>.NativeClassPtr, "LHNNLMNBDAA");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique>.NativeClassPtr);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique>.NativeClassPtr, "<>1__state");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique>.NativeClassPtr, "<>2__current");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeFieldInfoPtr_field_Public_Account_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique>.NativeClassPtr, "<>4__this");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique>.NativeClassPtr, "<>8__1");
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique>.NativeClassPtr, 100680269);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique>.NativeClassPtr, 100680270);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique>.NativeClassPtr, 100680271);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique>.NativeClassPtr, 100680272);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique>.NativeClassPtr, 100680273);
			Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique>.NativeClassPtr, 100680274);
		}

		// Token: 0x060067D1 RID: 26577 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001384 RID: 4996
		// (get) Token: 0x060067D2 RID: 26578 RVA: 0x00230DBC File Offset: 0x0022EFBC
		// (set) Token: 0x060067D3 RID: 26579 RVA: 0x00230DE4 File Offset: 0x0022EFE4
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17001385 RID: 4997
		// (get) Token: 0x060067D4 RID: 26580 RVA: 0x00230E08 File Offset: 0x0022F008
		// (set) Token: 0x060067D5 RID: 26581 RVA: 0x00230E3C File Offset: 0x0022F03C
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001386 RID: 4998
		// (get) Token: 0x060067D6 RID: 26582 RVA: 0x00230E64 File Offset: 0x0022F064
		// (set) Token: 0x060067D7 RID: 26583 RVA: 0x00230E98 File Offset: 0x0022F098
		public unsafe Account field_Public_Account_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeFieldInfoPtr_field_Public_Account_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeFieldInfoPtr_field_Public_Account_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001387 RID: 4999
		// (get) Token: 0x060067D8 RID: 26584 RVA: 0x00230EC0 File Offset: 0x0022F0C0
		// (set) Token: 0x060067D9 RID: 26585 RVA: 0x00230EF4 File Offset: 0x0022F0F4
		public unsafe Account.ObjectNPrivateSealedAcSitiUnique __8__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeFieldInfoPtr___8__1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Account.ObjectNPrivateSealedAcSitiUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Account.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAc3VoObMoInVoBoUnique.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005565 RID: 21861
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04005566 RID: 21862
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04005567 RID: 21863
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Account_0;

		// Token: 0x04005568 RID: 21864
		private static readonly IntPtr NativeFieldInfoPtr___8__1;

		// Token: 0x04005569 RID: 21865
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400556A RID: 21866
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400556B RID: 21867
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400556C RID: 21868
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400556D RID: 21869
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400556E RID: 21870
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
