using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Token: 0x020003AA RID: 938
public class UserReportingScript : MonoBehaviour
{
	// Token: 0x0600A6D3 RID: 42707 RVA: 0x00372E84 File Offset: 0x00371084
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393756, XrefRangeEnd = 393838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6D4 RID: 42708 RVA: 0x00372EC8 File Offset: 0x003710C8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393838, XrefRangeEnd = 393841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_0(bool param_1, Object1PublicLi1ObCGLi1ObDAHFLiUnique param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6D5 RID: 42709 RVA: 0x00372F34 File Offset: 0x00371134
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 393881, RefRangeEnd = 393883, XrefRangeStart = 393841, XrefRangeEnd = 393881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6D6 RID: 42710 RVA: 0x00372F78 File Offset: 0x00371178
	[CallerCount(0)]
	public unsafe Object1PublicLi1ObCGLi1ObDAHFLiUnique Method_Public_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Public_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object1PublicLi1ObCGLi1ObDAHFLiUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6D7 RID: 42711 RVA: 0x00372FD0 File Offset: 0x003711D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393883, XrefRangeEnd = 393895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe UserReportingScript()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr__ctor_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6D8 RID: 42712 RVA: 0x0037301C File Offset: 0x0037121C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 393912, RefRangeEnd = 393913, XrefRangeStart = 393895, XrefRangeEnd = 393912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_0(Object1PublicLi1ObCGLi1ObDAHFLiUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A6D9 RID: 42713 RVA: 0x00373078 File Offset: 0x00371278
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_1(bool param_1, Object1PublicLi1ObCGLi1ObDAHFLiUnique param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6DA RID: 42714 RVA: 0x003730E4 File Offset: 0x003712E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393913, XrefRangeEnd = 393916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_2(bool param_1, Object1PublicLi1ObCGLi1ObDAHFLiUnique param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6DB RID: 42715 RVA: 0x00373150 File Offset: 0x00371350
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393916, XrefRangeEnd = 393920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6DC RID: 42716 RVA: 0x00373194 File Offset: 0x00371394
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393920, XrefRangeEnd = 393948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6DD RID: 42717 RVA: 0x003731D8 File Offset: 0x003713D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393948, XrefRangeEnd = 393949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Protected_Virtual_New_Void_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UserReportingScript.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6DE RID: 42718 RVA: 0x00373228 File Offset: 0x00371428
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393949, XrefRangeEnd = 393953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicInObInLBMDInDPONInDGUnique Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInObInLBMDInDPONInDGUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6DF RID: 42719 RVA: 0x00373280 File Offset: 0x00371480
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 394003, RefRangeEnd = 394004, XrefRangeStart = 393953, XrefRangeEnd = 394003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SubmitUserReport()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_SubmitUserReport_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6E0 RID: 42720 RVA: 0x003732C4 File Offset: 0x003714C4
	[CallerCount(0)]
	public unsafe EnumPublicSealedvaIdCrShSu5vUnique Method_Public_EnumPublicSealedvaIdCrShSu5vUnique_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Public_EnumPublicSealedvaIdCrShSu5vUnique_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600A6E1 RID: 42721 RVA: 0x00373314 File Offset: 0x00371514
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 394004, XrefRangeEnd = 394062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_1(Object1PublicLi1ObCGLi1ObDAHFLiUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A6E2 RID: 42722 RVA: 0x00373370 File Offset: 0x00371570
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 394062, XrefRangeEnd = 394146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6E3 RID: 42723 RVA: 0x003733B4 File Offset: 0x003715B4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 394146, XrefRangeEnd = 394156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Single_Single_PDM_0(float param_1, float param_2)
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
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Single_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6E4 RID: 42724 RVA: 0x0037341C File Offset: 0x0037161C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 394156, XrefRangeEnd = 394159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6E5 RID: 42725 RVA: 0x00373460 File Offset: 0x00371660
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0(Object1PublicLi1ObCGLi1ObDAHFLiUnique param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600A6E6 RID: 42726 RVA: 0x003734BC File Offset: 0x003716BC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 394199, RefRangeEnd = 394200, XrefRangeStart = 394159, XrefRangeEnd = 394199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CreateUserReport()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_CreateUserReport_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x170020B6 RID: 8374
	// (get) Token: 0x0600A6E7 RID: 42727 RVA: 0x00373500 File Offset: 0x00371700
	// (set) Token: 0x0600A6ED RID: 42733 RVA: 0x003736FC File Offset: 0x003718FC
	public unsafe Object1PublicLi1ObCGLi1ObDAHFLiUnique prop_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_get_CurrentUserReport_Public_get_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object1PublicLi1ObCGLi1ObDAHFLiUnique>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_set_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x0600A6E8 RID: 42728 RVA: 0x00373558 File Offset: 0x00371758
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 394205, RefRangeEnd = 394207, XrefRangeStart = 394200, XrefRangeEnd = 394205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600A6E9 RID: 42729 RVA: 0x003735B0 File Offset: 0x003717B0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 394211, RefRangeEnd = 394212, XrefRangeStart = 394207, XrefRangeEnd = 394211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicInObInLBMDInDPONInDGUnique Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInObInLBMDInDPONInDGUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6EA RID: 42730 RVA: 0x00373608 File Offset: 0x00371808
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 394212, XrefRangeEnd = 394240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6EB RID: 42731 RVA: 0x0037364C File Offset: 0x0037184C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 394240, XrefRangeEnd = 394244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicInObInLBMDInDPONInDGUnique Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInObInLBMDInDPONInDGUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6EC RID: 42732 RVA: 0x003736A4 File Offset: 0x003718A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 394244, XrefRangeEnd = 394248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicInObInLBMDInDPONInDGUnique Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInObInLBMDInDPONInDGUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6EE RID: 42734 RVA: 0x00373758 File Offset: 0x00371958
	[CallerCount(0)]
	public unsafe bool IsSubmitting()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_IsSubmitting_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x170020B7 RID: 8375
	// (get) Token: 0x0600A6EF RID: 42735 RVA: 0x003737A8 File Offset: 0x003719A8
	public unsafe EnumPublicSealedvaIdCrShSu5vUnique prop_EnumPublicSealedvaIdCrShSu5vUnique_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_get_State_Public_get_EnumPublicSealedvaIdCrShSu5vUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600A6F0 RID: 42736 RVA: 0x003737F8 File Offset: 0x003719F8
	[CallerCount(0)]
	public unsafe Object1PublicLi1ObCGLi1ObDAHFLiUnique Method_Public_Object1PublicLi1ObCGLi1ObDAHFLiUnique_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Public_Object1PublicLi1ObCGLi1ObDAHFLiUnique_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object1PublicLi1ObCGLi1ObDAHFLiUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6F1 RID: 42737 RVA: 0x00373850 File Offset: 0x00371A50
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 394248, XrefRangeEnd = 394252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicInObInLBMDInDPONInDGUnique Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectPublicInObInLBMDInDPONInDGUnique>(intPtr3) : null;
	}

	// Token: 0x0600A6F2 RID: 42738 RVA: 0x003738A8 File Offset: 0x00371AA8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 394252, XrefRangeEnd = 394292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6F3 RID: 42739 RVA: 0x003738EC File Offset: 0x00371AEC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CancelUserReport()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_CancelUserReport_Public_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6F4 RID: 42740 RVA: 0x00373930 File Offset: 0x00371B30
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 394297, RefRangeEnd = 394299, XrefRangeStart = 394292, XrefRangeEnd = 394297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x0600A6F5 RID: 42741 RVA: 0x00373988 File Offset: 0x00371B88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Method_Protected_Virtual_New_Void_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UserReportingScript.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6F6 RID: 42742 RVA: 0x003739D8 File Offset: 0x00371BD8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 394299, XrefRangeEnd = 394328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6F7 RID: 42743 RVA: 0x00373A1C File Offset: 0x00371C1C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_3(bool param_1, Object1PublicLi1ObCGLi1ObDAHFLiUnique param_2)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref param_1;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600A6F8 RID: 42744 RVA: 0x00373A88 File Offset: 0x00371C88
	// Note: this type is marked as 'beforefieldinit'.
	static UserReportingScript()
	{
		Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "UserReportingScript");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr);
		UserReportingScript.NativeFieldInfoPtr_CategoryDropdown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "CategoryDropdown");
		UserReportingScript.NativeFieldInfoPtr_DescriptionInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "DescriptionInput");
		UserReportingScript.NativeFieldInfoPtr_ErrorPopup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "ErrorPopup");
		UserReportingScript.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "EAGNDPOPEMB");
		UserReportingScript.NativeFieldInfoPtr_IsHotkeyEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "IsHotkeyEnabled");
		UserReportingScript.NativeFieldInfoPtr_IsInSilentMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "IsInSilentMode");
		UserReportingScript.NativeFieldInfoPtr_IsSelfReporting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "IsSelfReporting");
		UserReportingScript.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "ACGJDBHDEOF");
		UserReportingScript.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "OHNPEIECCOO");
		UserReportingScript.NativeFieldInfoPtr_ProgressText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "ProgressText");
		UserReportingScript.NativeFieldInfoPtr_SendEventsToAnalytics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "SendEventsToAnalytics");
		UserReportingScript.NativeFieldInfoPtr_SubmittingPopup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "SubmittingPopup");
		UserReportingScript.NativeFieldInfoPtr_SummaryInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "SummaryInput");
		UserReportingScript.NativeFieldInfoPtr_ThumbnailViewer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "ThumbnailViewer");
		UserReportingScript.NativeFieldInfoPtr_field_Private_ObjectPublicIEnumeratorInBFWaLNObFDObUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "KKGKOCNBCLM");
		UserReportingScript.NativeFieldInfoPtr_UserReportButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "UserReportButton");
		UserReportingScript.NativeFieldInfoPtr_UserReportForm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "UserReportForm");
		UserReportingScript.NativeFieldInfoPtr_UserReportingPlatform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "UserReportingPlatform");
		UserReportingScript.NativeFieldInfoPtr_UserReportSubmitting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "UserReportSubmitting");
		UserReportingScript.NativeFieldInfoPtr_field_Private_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "<DCLGDMOMMNJ>k__BackingField");
		UserReportingScript.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689490);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689491);
		UserReportingScript.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689492);
		UserReportingScript.NativeMethodInfoPtr_Method_Public_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689493);
		UserReportingScript.NativeMethodInfoPtr__ctor_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689494);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689495);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689496);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689497);
		UserReportingScript.NativeMethodInfoPtr_Method_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689498);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689499);
		UserReportingScript.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689500);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689501);
		UserReportingScript.NativeMethodInfoPtr_SubmitUserReport_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689502);
		UserReportingScript.NativeMethodInfoPtr_Method_Public_EnumPublicSealedvaIdCrShSu5vUnique_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689503);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689504);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689505);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Single_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689506);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689507);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689508);
		UserReportingScript.NativeMethodInfoPtr_CreateUserReport_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689509);
		UserReportingScript.NativeMethodInfoPtr_get_CurrentUserReport_Public_get_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689510);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689511);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689512);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689513);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689514);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689515);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_set_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689516);
		UserReportingScript.NativeMethodInfoPtr_IsSubmitting_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689517);
		UserReportingScript.NativeMethodInfoPtr_get_State_Public_get_EnumPublicSealedvaIdCrShSu5vUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689518);
		UserReportingScript.NativeMethodInfoPtr_Method_Public_Object1PublicLi1ObCGLi1ObDAHFLiUnique_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689519);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689520);
		UserReportingScript.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689521);
		UserReportingScript.NativeMethodInfoPtr_CancelUserReport_Public_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689522);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689523);
		UserReportingScript.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689524);
		UserReportingScript.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689525);
		UserReportingScript.NativeMethodInfoPtr_Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, 100689526);
	}

	// Token: 0x0600A6F9 RID: 42745 RVA: 0x000057FC File Offset: 0x000039FC
	public UserReportingScript(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170020A2 RID: 8354
	// (get) Token: 0x0600A6FA RID: 42746 RVA: 0x00373F2C File Offset: 0x0037212C
	// (set) Token: 0x0600A6FB RID: 42747 RVA: 0x00373F60 File Offset: 0x00372160
	public unsafe Dropdown CategoryDropdown
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_CategoryDropdown);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dropdown>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_CategoryDropdown), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170020A3 RID: 8355
	// (get) Token: 0x0600A6FC RID: 42748 RVA: 0x00373F88 File Offset: 0x00372188
	// (set) Token: 0x0600A6FD RID: 42749 RVA: 0x00373FBC File Offset: 0x003721BC
	public unsafe InputField DescriptionInput
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_DescriptionInput);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputField>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_DescriptionInput), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170020A4 RID: 8356
	// (get) Token: 0x0600A6FE RID: 42750 RVA: 0x00373FE4 File Offset: 0x003721E4
	// (set) Token: 0x0600A6FF RID: 42751 RVA: 0x00374018 File Offset: 0x00372218
	public unsafe Canvas ErrorPopup
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_ErrorPopup);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Canvas>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_ErrorPopup), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170020A5 RID: 8357
	// (get) Token: 0x0600A700 RID: 42752 RVA: 0x00374040 File Offset: 0x00372240
	// (set) Token: 0x0600A701 RID: 42753 RVA: 0x00374068 File Offset: 0x00372268
	public unsafe bool field_Private_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_field_Private_Boolean_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
		}
	}

	// Token: 0x170020A6 RID: 8358
	// (get) Token: 0x0600A702 RID: 42754 RVA: 0x0037408C File Offset: 0x0037228C
	// (set) Token: 0x0600A703 RID: 42755 RVA: 0x003740B4 File Offset: 0x003722B4
	public unsafe bool IsHotkeyEnabled
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_IsHotkeyEnabled);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_IsHotkeyEnabled)) = value;
		}
	}

	// Token: 0x170020A7 RID: 8359
	// (get) Token: 0x0600A704 RID: 42756 RVA: 0x003740D8 File Offset: 0x003722D8
	// (set) Token: 0x0600A705 RID: 42757 RVA: 0x00374100 File Offset: 0x00372300
	public unsafe bool IsInSilentMode
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_IsInSilentMode);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_IsInSilentMode)) = value;
		}
	}

	// Token: 0x170020A8 RID: 8360
	// (get) Token: 0x0600A706 RID: 42758 RVA: 0x00374124 File Offset: 0x00372324
	// (set) Token: 0x0600A707 RID: 42759 RVA: 0x0037414C File Offset: 0x0037234C
	public unsafe bool IsSelfReporting
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_IsSelfReporting);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_IsSelfReporting)) = value;
		}
	}

	// Token: 0x170020A9 RID: 8361
	// (get) Token: 0x0600A708 RID: 42760 RVA: 0x00374170 File Offset: 0x00372370
	// (set) Token: 0x0600A709 RID: 42761 RVA: 0x00374198 File Offset: 0x00372398
	public unsafe bool field_Private_Boolean_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_field_Private_Boolean_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
		}
	}

	// Token: 0x170020AA RID: 8362
	// (get) Token: 0x0600A70A RID: 42762 RVA: 0x003741BC File Offset: 0x003723BC
	// (set) Token: 0x0600A70B RID: 42763 RVA: 0x003741E4 File Offset: 0x003723E4
	public unsafe bool field_Private_Boolean_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_field_Private_Boolean_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
		}
	}

	// Token: 0x170020AB RID: 8363
	// (get) Token: 0x0600A70C RID: 42764 RVA: 0x00374208 File Offset: 0x00372408
	// (set) Token: 0x0600A70D RID: 42765 RVA: 0x0037423C File Offset: 0x0037243C
	public unsafe Text ProgressText
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_ProgressText);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_ProgressText), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170020AC RID: 8364
	// (get) Token: 0x0600A70E RID: 42766 RVA: 0x00374264 File Offset: 0x00372464
	// (set) Token: 0x0600A70F RID: 42767 RVA: 0x0037428C File Offset: 0x0037248C
	public unsafe bool SendEventsToAnalytics
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_SendEventsToAnalytics);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_SendEventsToAnalytics)) = value;
		}
	}

	// Token: 0x170020AD RID: 8365
	// (get) Token: 0x0600A710 RID: 42768 RVA: 0x003742B0 File Offset: 0x003724B0
	// (set) Token: 0x0600A711 RID: 42769 RVA: 0x003742E4 File Offset: 0x003724E4
	public unsafe Canvas SubmittingPopup
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_SubmittingPopup);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Canvas>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_SubmittingPopup), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170020AE RID: 8366
	// (get) Token: 0x0600A712 RID: 42770 RVA: 0x0037430C File Offset: 0x0037250C
	// (set) Token: 0x0600A713 RID: 42771 RVA: 0x00374340 File Offset: 0x00372540
	public unsafe InputField SummaryInput
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_SummaryInput);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputField>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_SummaryInput), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170020AF RID: 8367
	// (get) Token: 0x0600A714 RID: 42772 RVA: 0x00374368 File Offset: 0x00372568
	// (set) Token: 0x0600A715 RID: 42773 RVA: 0x0037439C File Offset: 0x0037259C
	public unsafe Image ThumbnailViewer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_ThumbnailViewer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_ThumbnailViewer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170020B0 RID: 8368
	// (get) Token: 0x0600A716 RID: 42774 RVA: 0x003743C4 File Offset: 0x003725C4
	// (set) Token: 0x0600A717 RID: 42775 RVA: 0x003743F8 File Offset: 0x003725F8
	public unsafe ObjectPublicIEnumeratorInBFWaLNObFDObUnique field_Private_ObjectPublicIEnumeratorInBFWaLNObFDObUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_field_Private_ObjectPublicIEnumeratorInBFWaLNObFDObUnique_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicIEnumeratorInBFWaLNObFDObUnique>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_field_Private_ObjectPublicIEnumeratorInBFWaLNObFDObUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170020B1 RID: 8369
	// (get) Token: 0x0600A718 RID: 42776 RVA: 0x00374420 File Offset: 0x00372620
	// (set) Token: 0x0600A719 RID: 42777 RVA: 0x00374454 File Offset: 0x00372654
	public unsafe Button UserReportButton
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_UserReportButton);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Button>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_UserReportButton), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170020B2 RID: 8370
	// (get) Token: 0x0600A71A RID: 42778 RVA: 0x0037447C File Offset: 0x0037267C
	// (set) Token: 0x0600A71B RID: 42779 RVA: 0x003744B0 File Offset: 0x003726B0
	public unsafe Canvas UserReportForm
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_UserReportForm);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Canvas>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_UserReportForm), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170020B3 RID: 8371
	// (get) Token: 0x0600A71C RID: 42780 RVA: 0x003744D8 File Offset: 0x003726D8
	// (set) Token: 0x0600A71D RID: 42781 RVA: 0x00374500 File Offset: 0x00372700
	public unsafe UserReportingPlatformType UserReportingPlatform
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_UserReportingPlatform);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_UserReportingPlatform)) = value;
		}
	}

	// Token: 0x170020B4 RID: 8372
	// (get) Token: 0x0600A71E RID: 42782 RVA: 0x00374524 File Offset: 0x00372724
	// (set) Token: 0x0600A71F RID: 42783 RVA: 0x00374558 File Offset: 0x00372758
	public unsafe UnityEvent UserReportSubmitting
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_UserReportSubmitting);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_UserReportSubmitting), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170020B5 RID: 8373
	// (get) Token: 0x0600A720 RID: 42784 RVA: 0x00374580 File Offset: 0x00372780
	// (set) Token: 0x0600A721 RID: 42785 RVA: 0x003745B4 File Offset: 0x003727B4
	public unsafe Object1PublicLi1ObCGLi1ObDAHFLiUnique field_Private_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_field_Private_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object1PublicLi1ObCGLi1ObDAHFLiUnique>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.NativeFieldInfoPtr_field_Private_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x040086CB RID: 34507
	private static readonly IntPtr NativeFieldInfoPtr_CategoryDropdown;

	// Token: 0x040086CC RID: 34508
	private static readonly IntPtr NativeFieldInfoPtr_DescriptionInput;

	// Token: 0x040086CD RID: 34509
	private static readonly IntPtr NativeFieldInfoPtr_ErrorPopup;

	// Token: 0x040086CE RID: 34510
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

	// Token: 0x040086CF RID: 34511
	private static readonly IntPtr NativeFieldInfoPtr_IsHotkeyEnabled;

	// Token: 0x040086D0 RID: 34512
	private static readonly IntPtr NativeFieldInfoPtr_IsInSilentMode;

	// Token: 0x040086D1 RID: 34513
	private static readonly IntPtr NativeFieldInfoPtr_IsSelfReporting;

	// Token: 0x040086D2 RID: 34514
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

	// Token: 0x040086D3 RID: 34515
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

	// Token: 0x040086D4 RID: 34516
	private static readonly IntPtr NativeFieldInfoPtr_ProgressText;

	// Token: 0x040086D5 RID: 34517
	private static readonly IntPtr NativeFieldInfoPtr_SendEventsToAnalytics;

	// Token: 0x040086D6 RID: 34518
	private static readonly IntPtr NativeFieldInfoPtr_SubmittingPopup;

	// Token: 0x040086D7 RID: 34519
	private static readonly IntPtr NativeFieldInfoPtr_SummaryInput;

	// Token: 0x040086D8 RID: 34520
	private static readonly IntPtr NativeFieldInfoPtr_ThumbnailViewer;

	// Token: 0x040086D9 RID: 34521
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_ObjectPublicIEnumeratorInBFWaLNObFDObUnique_0;

	// Token: 0x040086DA RID: 34522
	private static readonly IntPtr NativeFieldInfoPtr_UserReportButton;

	// Token: 0x040086DB RID: 34523
	private static readonly IntPtr NativeFieldInfoPtr_UserReportForm;

	// Token: 0x040086DC RID: 34524
	private static readonly IntPtr NativeFieldInfoPtr_UserReportingPlatform;

	// Token: 0x040086DD RID: 34525
	private static readonly IntPtr NativeFieldInfoPtr_UserReportSubmitting;

	// Token: 0x040086DE RID: 34526
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0;

	// Token: 0x040086DF RID: 34527
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x040086E0 RID: 34528
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_0;

	// Token: 0x040086E1 RID: 34529
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x040086E2 RID: 34530
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0;

	// Token: 0x040086E3 RID: 34531
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_1;

	// Token: 0x040086E4 RID: 34532
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_0;

	// Token: 0x040086E5 RID: 34533
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_1;

	// Token: 0x040086E6 RID: 34534
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_2;

	// Token: 0x040086E7 RID: 34535
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_0;

	// Token: 0x040086E8 RID: 34536
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x040086E9 RID: 34537
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_0;

	// Token: 0x040086EA RID: 34538
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_0;

	// Token: 0x040086EB RID: 34539
	private static readonly IntPtr NativeMethodInfoPtr_SubmitUserReport_Public_Void_1;

	// Token: 0x040086EC RID: 34540
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_EnumPublicSealedvaIdCrShSu5vUnique_PDM_0;

	// Token: 0x040086ED RID: 34541
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_1;

	// Token: 0x040086EE RID: 34542
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x040086EF RID: 34543
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_Single_PDM_0;

	// Token: 0x040086F0 RID: 34544
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x040086F1 RID: 34545
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0;

	// Token: 0x040086F2 RID: 34546
	private static readonly IntPtr NativeMethodInfoPtr_CreateUserReport_Public_Void_1;

	// Token: 0x040086F3 RID: 34547
	private static readonly IntPtr NativeMethodInfoPtr_get_CurrentUserReport_Public_get_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0;

	// Token: 0x040086F4 RID: 34548
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_0;

	// Token: 0x040086F5 RID: 34549
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_0;

	// Token: 0x040086F6 RID: 34550
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

	// Token: 0x040086F7 RID: 34551
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_1;

	// Token: 0x040086F8 RID: 34552
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_2;

	// Token: 0x040086F9 RID: 34553
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Object1PublicLi1ObCGLi1ObDAHFLiUnique_0;

	// Token: 0x040086FA RID: 34554
	private static readonly IntPtr NativeMethodInfoPtr_IsSubmitting_Public_Boolean_0;

	// Token: 0x040086FB RID: 34555
	private static readonly IntPtr NativeMethodInfoPtr_get_State_Public_get_EnumPublicSealedvaIdCrShSu5vUnique_0;

	// Token: 0x040086FC RID: 34556
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Object1PublicLi1ObCGLi1ObDAHFLiUnique_1;

	// Token: 0x040086FD RID: 34557
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_ObjectPublicInObInLBMDInDPONInDGUnique_PDM_3;

	// Token: 0x040086FE RID: 34558
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x040086FF RID: 34559
	private static readonly IntPtr NativeMethodInfoPtr_CancelUserReport_Public_Void_1;

	// Token: 0x04008700 RID: 34560
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_PDM_1;

	// Token: 0x04008701 RID: 34561
	private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_1;

	// Token: 0x04008702 RID: 34562
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x04008703 RID: 34563
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Boolean_Object1PublicLi1ObCGLi1ObDAHFLiUnique_PDM_3;

	// Token: 0x020003AB RID: 939
	[ObfuscatedName("UserReportingScript/BPBJJDKNAKK")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600A722 RID: 42786 RVA: 0x003745DC File Offset: 0x003727DC
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600A723 RID: 42787 RVA: 0x0037463C File Offset: 0x0037283C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A724 RID: 42788 RVA: 0x00374680 File Offset: 0x00372880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393745, XrefRangeEnd = 393750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170020BB RID: 8379
		// (get) Token: 0x0600A725 RID: 42789 RVA: 0x003746D0 File Offset: 0x003728D0
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600A726 RID: 42790 RVA: 0x00374728 File Offset: 0x00372928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 393750, XrefRangeEnd = 393756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170020BC RID: 8380
		// (get) Token: 0x0600A727 RID: 42791 RVA: 0x0037476C File Offset: 0x0037296C
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600A728 RID: 42792 RVA: 0x003747C4 File Offset: 0x003729C4
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique()
		{
			Il2CppClassPointerStore<UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "BPBJJDKNAKK");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique>.NativeClassPtr);
			UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique>.NativeClassPtr, "<>1__state");
			UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique>.NativeClassPtr, "<>2__current");
			UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeFieldInfoPtr_field_Public_UserReportingScript_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique>.NativeClassPtr, "<>4__this");
			UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique>.NativeClassPtr, 100689527);
			UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique>.NativeClassPtr, 100689528);
			UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique>.NativeClassPtr, 100689529);
			UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique>.NativeClassPtr, 100689530);
			UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique>.NativeClassPtr, 100689531);
			UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique>.NativeClassPtr, 100689532);
		}

		// Token: 0x0600A729 RID: 42793 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170020B8 RID: 8376
		// (get) Token: 0x0600A72A RID: 42794 RVA: 0x003748A4 File Offset: 0x00372AA4
		// (set) Token: 0x0600A72B RID: 42795 RVA: 0x003748CC File Offset: 0x00372ACC
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170020B9 RID: 8377
		// (get) Token: 0x0600A72C RID: 42796 RVA: 0x003748F0 File Offset: 0x00372AF0
		// (set) Token: 0x0600A72D RID: 42797 RVA: 0x00374924 File Offset: 0x00372B24
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170020BA RID: 8378
		// (get) Token: 0x0600A72E RID: 42798 RVA: 0x0037494C File Offset: 0x00372B4C
		// (set) Token: 0x0600A72F RID: 42799 RVA: 0x00374980 File Offset: 0x00372B80
		public unsafe UserReportingScript field_Public_UserReportingScript_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeFieldInfoPtr_field_Public_UserReportingScript_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UserReportingScript>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserReportingScript.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObUsObObUnique.NativeFieldInfoPtr_field_Public_UserReportingScript_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008704 RID: 34564
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04008705 RID: 34565
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04008706 RID: 34566
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_UserReportingScript_0;

		// Token: 0x04008707 RID: 34567
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04008708 RID: 34568
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04008709 RID: 34569
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400870A RID: 34570
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x0400870B RID: 34571
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400870C RID: 34572
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}

	// Token: 0x020003AC RID: 940
	[ObfuscatedName("UserReportingScript/<>c")]
	[Serializable]
	public sealed class ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600A730 RID: 42800 RVA: 0x003749A8 File Offset: 0x00372BA8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_Single_Single_0(float upload, float download)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref upload;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref download;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeMethodInfoPtr_Method_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A731 RID: 42801 RVA: 0x00374A10 File Offset: 0x00372C10
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_ValueTypePublicSealedStInStILJMFIStInAADIUnique_0(ValueTypePublicSealedStInStILJMFIStInAADIUnique s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeMethodInfoPtr_Method_Internal_Void_ValueTypePublicSealedStInStILJMFIStInAADIUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600A732 RID: 42802 RVA: 0x00374A70 File Offset: 0x00372C70
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_Boolean_Il2CppStructArray_1_Byte_0(bool result, Il2CppStructArray<byte> bytes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref result;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeMethodInfoPtr_Method_Internal_Void_Boolean_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A733 RID: 42803 RVA: 0x00374ADC File Offset: 0x00372CDC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_ValueTypePublicSealedStInStILJMFIStInAADIUnique_1(ValueTypePublicSealedStInStILJMFIStInAADIUnique s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(s));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeMethodInfoPtr_Method_Internal_Void_ValueTypePublicSealedStInStILJMFIStInAADIUnique_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600A734 RID: 42804 RVA: 0x00374B3C File Offset: 0x00372D3C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600A735 RID: 42805 RVA: 0x00374B88 File Offset: 0x00372D88
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique()
		{
			Il2CppClassPointerStore<UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UserReportingScript>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique>.NativeClassPtr);
			UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique>.NativeClassPtr, "<>9");
			UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique>.NativeClassPtr, "<>9__29_0");
			UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeFieldInfoPtr___9__29_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique>.NativeClassPtr, "<>9__29_1");
			UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeFieldInfoPtr___9__33_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique>.NativeClassPtr, "<>9__33_0");
			UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeFieldInfoPtr___9__33_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique>.NativeClassPtr, "<>9__33_1");
			UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeMethodInfoPtr_Method_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique>.NativeClassPtr, 100689533);
			UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeMethodInfoPtr_Method_Internal_Void_ValueTypePublicSealedStInStILJMFIStInAADIUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique>.NativeClassPtr, 100689534);
			UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeMethodInfoPtr_Method_Internal_Void_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique>.NativeClassPtr, 100689535);
			UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeMethodInfoPtr_Method_Internal_Void_ValueTypePublicSealedStInStILJMFIStInAADIUnique_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique>.NativeClassPtr, 100689536);
			UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique>.NativeClassPtr, 100689537);
		}

		// Token: 0x0600A736 RID: 42806 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170020BD RID: 8381
		// (get) Token: 0x0600A737 RID: 42807 RVA: 0x00374C7C File Offset: 0x00372E7C
		// (set) Token: 0x0600A738 RID: 42808 RVA: 0x00374CA7 File Offset: 0x00372EA7
		public unsafe static UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique __9
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170020BE RID: 8382
		// (get) Token: 0x0600A739 RID: 42809 RVA: 0x00374CBC File Offset: 0x00372EBC
		// (set) Token: 0x0600A73A RID: 42810 RVA: 0x00374CE7 File Offset: 0x00372EE7
		public unsafe static Action<ValueTypePublicSealedStInStILJMFIStInAADIUnique> __9__29_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ValueTypePublicSealedStInStILJMFIStInAADIUnique>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeFieldInfoPtr___9__29_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170020BF RID: 8383
		// (get) Token: 0x0600A73B RID: 42811 RVA: 0x00374CFC File Offset: 0x00372EFC
		// (set) Token: 0x0600A73C RID: 42812 RVA: 0x00374D27 File Offset: 0x00372F27
		public unsafe static Action<ValueTypePublicSealedStInStILJMFIStInAADIUnique> __9__29_1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeFieldInfoPtr___9__29_1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ValueTypePublicSealedStInStILJMFIStInAADIUnique>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeFieldInfoPtr___9__29_1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170020C0 RID: 8384
		// (get) Token: 0x0600A73D RID: 42813 RVA: 0x00374D3C File Offset: 0x00372F3C
		// (set) Token: 0x0600A73E RID: 42814 RVA: 0x00374D67 File Offset: 0x00372F67
		public unsafe static Action<float, float> __9__33_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeFieldInfoPtr___9__33_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeFieldInfoPtr___9__33_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170020C1 RID: 8385
		// (get) Token: 0x0600A73F RID: 42815 RVA: 0x00374D7C File Offset: 0x00372F7C
		// (set) Token: 0x0600A740 RID: 42816 RVA: 0x00374DA7 File Offset: 0x00372FA7
		public unsafe static Action<bool, Il2CppStructArray<byte>> __9__33_1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeFieldInfoPtr___9__33_1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, Il2CppStructArray<byte>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UserReportingScript.ObjectCompilerGeneratedNPrivateSealedObAc12ObAc1SiBoObUnique.NativeFieldInfoPtr___9__33_1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400870D RID: 34573
		private static readonly IntPtr NativeFieldInfoPtr___9;

		// Token: 0x0400870E RID: 34574
		private static readonly IntPtr NativeFieldInfoPtr___9__29_0;

		// Token: 0x0400870F RID: 34575
		private static readonly IntPtr NativeFieldInfoPtr___9__29_1;

		// Token: 0x04008710 RID: 34576
		private static readonly IntPtr NativeFieldInfoPtr___9__33_0;

		// Token: 0x04008711 RID: 34577
		private static readonly IntPtr NativeFieldInfoPtr___9__33_1;

		// Token: 0x04008712 RID: 34578
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_Single_Single_0;

		// Token: 0x04008713 RID: 34579
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_ValueTypePublicSealedStInStILJMFIStInAADIUnique_0;

		// Token: 0x04008714 RID: 34580
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x04008715 RID: 34581
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_ValueTypePublicSealedStInStILJMFIStInAADIUnique_1;

		// Token: 0x04008716 RID: 34582
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
