using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

// Token: 0x0200011A RID: 282
public class UnityMainThreadDispatcher : MonoBehaviour
{
	// Token: 0x06003512 RID: 13586 RVA: 0x0011CF64 File Offset: 0x0011B164
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128705, XrefRangeEnd = 128723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003513 RID: 13587 RVA: 0x0011CFA8 File Offset: 0x0011B1A8
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 128725, RefRangeEnd = 128733, XrefRangeStart = 128723, XrefRangeEnd = 128725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Action_PDM_0(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_Action_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003514 RID: 13588 RVA: 0x0011D004 File Offset: 0x0011B204
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128733, XrefRangeEnd = 128751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003515 RID: 13589 RVA: 0x0011D048 File Offset: 0x0011B248
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128751, XrefRangeEnd = 128756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_Action_PDM_0(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06003516 RID: 13590 RVA: 0x0011D0B8 File Offset: 0x0011B2B8
	[CallerCount(46)]
	[CachedScanResults(RefRangeStart = 128763, RefRangeEnd = 128809, XrefRangeStart = 128756, XrefRangeEnd = 128763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Enqueue(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Enqueue_Public_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003517 RID: 13591 RVA: 0x0011D114 File Offset: 0x0011B314
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128809, XrefRangeEnd = 128827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003518 RID: 13592 RVA: 0x0011D158 File Offset: 0x0011B358
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128827, XrefRangeEnd = 128832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_Action_PDM_1(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06003519 RID: 13593 RVA: 0x0011D1C8 File Offset: 0x0011B3C8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128832, XrefRangeEnd = 128839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Action_PDM_1(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_Action_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600351A RID: 13594 RVA: 0x0011D224 File Offset: 0x0011B424
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128839, XrefRangeEnd = 128856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_0()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600351B RID: 13595 RVA: 0x0011D268 File Offset: 0x0011B468
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 128882, RefRangeEnd = 128884, XrefRangeStart = 128856, XrefRangeEnd = 128882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_IEnumerator_PDM_0(IEnumerator param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_IEnumerator_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600351C RID: 13596 RVA: 0x0011D2C4 File Offset: 0x0011B4C4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128884, XrefRangeEnd = 128901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_1()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600351D RID: 13597 RVA: 0x0011D308 File Offset: 0x0011B508
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 128915, RefRangeEnd = 128918, XrefRangeStart = 128901, XrefRangeEnd = 128915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static UnityMainThreadDispatcher Method_Public_Static_UnityMainThreadDispatcher_PDM_0()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityMainThreadDispatcher>(intPtr3) : null;
	}

	// Token: 0x0600351E RID: 13598 RVA: 0x0011D350 File Offset: 0x0011B550
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 128932, RefRangeEnd = 128933, XrefRangeStart = 128918, XrefRangeEnd = 128932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static UnityMainThreadDispatcher Method_Public_Static_UnityMainThreadDispatcher_PDM_1()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_1, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityMainThreadDispatcher>(intPtr3) : null;
	}

	// Token: 0x0600351F RID: 13599 RVA: 0x0011D398 File Offset: 0x0011B598
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 128947, RefRangeEnd = 128950, XrefRangeStart = 128933, XrefRangeEnd = 128947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static UnityMainThreadDispatcher Method_Public_Static_UnityMainThreadDispatcher_PDM_2()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_2, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityMainThreadDispatcher>(intPtr3) : null;
	}

	// Token: 0x06003520 RID: 13600 RVA: 0x0011D3E0 File Offset: 0x0011B5E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128950, XrefRangeEnd = 128967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003521 RID: 13601 RVA: 0x0011D424 File Offset: 0x0011B624
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128967, XrefRangeEnd = 128972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_Action_PDM_2(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06003522 RID: 13602 RVA: 0x0011D494 File Offset: 0x0011B694
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128972, XrefRangeEnd = 128990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_2()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003523 RID: 13603 RVA: 0x0011D4D8 File Offset: 0x0011B6D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128990, XrefRangeEnd = 129008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003524 RID: 13604 RVA: 0x0011D51C File Offset: 0x0011B71C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129008, XrefRangeEnd = 129014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_3()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003525 RID: 13605 RVA: 0x0011D560 File Offset: 0x0011B760
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129014, XrefRangeEnd = 129031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003526 RID: 13606 RVA: 0x0011D5A4 File Offset: 0x0011B7A4
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 129038, RefRangeEnd = 129042, XrefRangeStart = 129031, XrefRangeEnd = 129038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Action_PDM_2(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_Action_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003527 RID: 13607 RVA: 0x0011D600 File Offset: 0x0011B800
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129042, XrefRangeEnd = 129060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_4()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003528 RID: 13608 RVA: 0x0011D644 File Offset: 0x0011B844
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 129068, RefRangeEnd = 129070, XrefRangeStart = 129060, XrefRangeEnd = 129068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_PDM_0()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003529 RID: 13609 RVA: 0x0011D688 File Offset: 0x0011B888
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129070, XrefRangeEnd = 129076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600352A RID: 13610 RVA: 0x0011D6CC File Offset: 0x0011B8CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129076, XrefRangeEnd = 129081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_Action_PDM_3(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x0600352B RID: 13611 RVA: 0x0011D73C File Offset: 0x0011B93C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129081, XrefRangeEnd = 129086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_Action_PDM_4(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x0600352C RID: 13612 RVA: 0x0011D7AC File Offset: 0x0011B9AC
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 129093, RefRangeEnd = 129095, XrefRangeStart = 129086, XrefRangeEnd = 129093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static UnityMainThreadDispatcher Method_Public_Static_UnityMainThreadDispatcher_PDM_3()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_3, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityMainThreadDispatcher>(intPtr3) : null;
	}

	// Token: 0x0600352D RID: 13613 RVA: 0x0011D7F4 File Offset: 0x0011B9F4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129095, XrefRangeEnd = 129121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_IEnumerator_PDM_1(IEnumerator param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_IEnumerator_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600352E RID: 13614 RVA: 0x0011D850 File Offset: 0x0011BA50
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129121, XrefRangeEnd = 129129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_PDM_1()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_1, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600352F RID: 13615 RVA: 0x0011D894 File Offset: 0x0011BA94
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 129143, RefRangeEnd = 129145, XrefRangeStart = 129129, XrefRangeEnd = 129143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static UnityMainThreadDispatcher Method_Public_Static_UnityMainThreadDispatcher_PDM_4()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_4, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityMainThreadDispatcher>(intPtr3) : null;
	}

	// Token: 0x06003530 RID: 13616 RVA: 0x0011D8DC File Offset: 0x0011BADC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129145, XrefRangeEnd = 129153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Exists()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Exists_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003531 RID: 13617 RVA: 0x0011D920 File Offset: 0x0011BB20
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 129160, RefRangeEnd = 129162, XrefRangeStart = 129153, XrefRangeEnd = 129160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Action_PDM_3(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_Action_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003532 RID: 13618 RVA: 0x0011D97C File Offset: 0x0011BB7C
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 128725, RefRangeEnd = 128733, XrefRangeStart = 128725, XrefRangeEnd = 128733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Action_PDM_4(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_Action_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003533 RID: 13619 RVA: 0x0011D9D8 File Offset: 0x0011BBD8
	[CallerCount(48)]
	[CachedScanResults(RefRangeStart = 129176, RefRangeEnd = 129224, XrefRangeStart = 129162, XrefRangeEnd = 129176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static UnityMainThreadDispatcher Instance()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Instance_Public_Static_UnityMainThreadDispatcher_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityMainThreadDispatcher>(intPtr3) : null;
	}

	// Token: 0x06003534 RID: 13620 RVA: 0x0011DA20 File Offset: 0x0011BC20
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 129231, RefRangeEnd = 129232, XrefRangeStart = 129224, XrefRangeEnd = 129231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static UnityMainThreadDispatcher Method_Public_Static_UnityMainThreadDispatcher_PDM_5()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_5, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityMainThreadDispatcher>(intPtr3) : null;
	}

	// Token: 0x06003535 RID: 13621 RVA: 0x0011DA68 File Offset: 0x0011BC68
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129232, XrefRangeEnd = 129249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003536 RID: 13622 RVA: 0x0011DAAC File Offset: 0x0011BCAC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129249, XrefRangeEnd = 129275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_IEnumerator_PDM_2(IEnumerator param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_IEnumerator_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003537 RID: 13623 RVA: 0x0011DB08 File Offset: 0x0011BD08
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 129280, RefRangeEnd = 129282, XrefRangeStart = 129275, XrefRangeEnd = 129280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_Action_PDM_5(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06003538 RID: 13624 RVA: 0x0011DB78 File Offset: 0x0011BD78
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129282, XrefRangeEnd = 129288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_7()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003539 RID: 13625 RVA: 0x0011DBBC File Offset: 0x0011BDBC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129288, XrefRangeEnd = 129296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_PDM_2()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_2, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600353A RID: 13626 RVA: 0x0011DC00 File Offset: 0x0011BE00
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129296, XrefRangeEnd = 129304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_PDM_3()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_3, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600353B RID: 13627 RVA: 0x0011DC44 File Offset: 0x0011BE44
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 129330, RefRangeEnd = 129331, XrefRangeStart = 129304, XrefRangeEnd = 129330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_IEnumerator_PDM_3(IEnumerator param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_IEnumerator_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600353C RID: 13628 RVA: 0x0011DCA0 File Offset: 0x0011BEA0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129331, XrefRangeEnd = 129336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_Action_PDM_6(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x0600353D RID: 13629 RVA: 0x0011DD10 File Offset: 0x0011BF10
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129336, XrefRangeEnd = 129354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_5()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600353E RID: 13630 RVA: 0x0011DD54 File Offset: 0x0011BF54
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 129361, RefRangeEnd = 129363, XrefRangeStart = 129354, XrefRangeEnd = 129361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static UnityMainThreadDispatcher Method_Public_Static_UnityMainThreadDispatcher_PDM_6()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_6, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityMainThreadDispatcher>(intPtr3) : null;
	}

	// Token: 0x0600353F RID: 13631 RVA: 0x0011DD9C File Offset: 0x0011BF9C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129363, XrefRangeEnd = 129369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_8()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003540 RID: 13632 RVA: 0x0011DDE0 File Offset: 0x0011BFE0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 129395, RefRangeEnd = 129396, XrefRangeStart = 129369, XrefRangeEnd = 129395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_IEnumerator_PDM_4(IEnumerator param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_IEnumerator_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003541 RID: 13633 RVA: 0x0011DE3C File Offset: 0x0011C03C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129396, XrefRangeEnd = 129413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003542 RID: 13634 RVA: 0x0011DE80 File Offset: 0x0011C080
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe UnityMainThreadDispatcher()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003543 RID: 13635 RVA: 0x0011DECC File Offset: 0x0011C0CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129413, XrefRangeEnd = 129418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_Action_PDM_7(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06003544 RID: 13636 RVA: 0x0011DF3C File Offset: 0x0011C13C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129418, XrefRangeEnd = 129424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_9()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003545 RID: 13637 RVA: 0x0011DF80 File Offset: 0x0011C180
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129424, XrefRangeEnd = 129429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_Action_PDM_8(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06003546 RID: 13638 RVA: 0x0011DFF0 File Offset: 0x0011C1F0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 129436, RefRangeEnd = 129437, XrefRangeStart = 129429, XrefRangeEnd = 129436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static UnityMainThreadDispatcher Method_Public_Static_UnityMainThreadDispatcher_PDM_7()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_7, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityMainThreadDispatcher>(intPtr3) : null;
	}

	// Token: 0x06003547 RID: 13639 RVA: 0x0011E038 File Offset: 0x0011C238
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 129463, RefRangeEnd = 129466, XrefRangeStart = 129437, XrefRangeEnd = 129463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Enqueue(IEnumerator param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Enqueue_Public_Void_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06003548 RID: 13640 RVA: 0x0011E094 File Offset: 0x0011C294
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129466, XrefRangeEnd = 129474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_PDM_4()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_4, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003549 RID: 13641 RVA: 0x0011E0D8 File Offset: 0x0011C2D8
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 129481, RefRangeEnd = 129488, XrefRangeStart = 129474, XrefRangeEnd = 129481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_Action_PDM_5(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_Action_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600354A RID: 13642 RVA: 0x0011E134 File Offset: 0x0011C334
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129488, XrefRangeEnd = 129496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_PDM_5()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_5, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600354B RID: 13643 RVA: 0x0011E178 File Offset: 0x0011C378
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129496, XrefRangeEnd = 129504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_PDM_6()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_6, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600354C RID: 13644 RVA: 0x0011E1BC File Offset: 0x0011C3BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129504, XrefRangeEnd = 129512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_PDM_7()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_7, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600354D RID: 13645 RVA: 0x0011E200 File Offset: 0x0011C400
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129512, XrefRangeEnd = 129529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_10()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600354E RID: 13646 RVA: 0x0011E244 File Offset: 0x0011C444
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129529, XrefRangeEnd = 129537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_PDM_8()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_8, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600354F RID: 13647 RVA: 0x0011E288 File Offset: 0x0011C488
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129537, XrefRangeEnd = 129543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_11()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003550 RID: 13648 RVA: 0x0011E2CC File Offset: 0x0011C4CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129543, XrefRangeEnd = 129551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_PDM_9()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_9, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003551 RID: 13649 RVA: 0x0011E310 File Offset: 0x0011C510
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129551, XrefRangeEnd = 129559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_PDM_10()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_10, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003552 RID: 13650 RVA: 0x0011E354 File Offset: 0x0011C554
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129559, XrefRangeEnd = 129564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_Action_PDM_9(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06003553 RID: 13651 RVA: 0x0011E3C4 File Offset: 0x0011C5C4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129564, XrefRangeEnd = 129569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Method_Private_IEnumerator_Action_PDM_10(Action param_1)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}
	}

	// Token: 0x06003554 RID: 13652 RVA: 0x0011E434 File Offset: 0x0011C634
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129569, XrefRangeEnd = 129575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void OnDestroy()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003555 RID: 13653 RVA: 0x0011E478 File Offset: 0x0011C678
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 129583, RefRangeEnd = 129585, XrefRangeStart = 129575, XrefRangeEnd = 129583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool Method_Public_Static_Boolean_PDM_11()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_11, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06003556 RID: 13654 RVA: 0x0011E4BC File Offset: 0x0011C6BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129585, XrefRangeEnd = 129602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_12()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003557 RID: 13655 RVA: 0x0011E500 File Offset: 0x0011C700
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 129616, RefRangeEnd = 129620, XrefRangeStart = 129602, XrefRangeEnd = 129616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static UnityMainThreadDispatcher Method_Public_Static_UnityMainThreadDispatcher_PDM_8()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_8, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityMainThreadDispatcher>(intPtr3) : null;
	}

	// Token: 0x06003558 RID: 13656 RVA: 0x0011E548 File Offset: 0x0011C748
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129620, XrefRangeEnd = 129637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_13()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06003559 RID: 13657 RVA: 0x0011E58C File Offset: 0x0011C78C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129637, XrefRangeEnd = 129654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_14()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600355A RID: 13658 RVA: 0x0011E5D0 File Offset: 0x0011C7D0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 129668, RefRangeEnd = 129670, XrefRangeStart = 129654, XrefRangeEnd = 129668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static UnityMainThreadDispatcher Method_Public_Static_UnityMainThreadDispatcher_PDM_9()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_9, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityMainThreadDispatcher>(intPtr3) : null;
	}

	// Token: 0x0600355B RID: 13659 RVA: 0x0011E618 File Offset: 0x0011C818
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129670, XrefRangeEnd = 129687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Private_Void_PDM_15()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600355C RID: 13660 RVA: 0x0011E65C File Offset: 0x0011C85C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 129687, XrefRangeEnd = 129705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Method_Public_Void_PDM_6()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600355D RID: 13661 RVA: 0x0011E6A0 File Offset: 0x0011C8A0
	// Note: this type is marked as 'beforefieldinit'.
	static UnityMainThreadDispatcher()
	{
		Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "UnityMainThreadDispatcher");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr);
		UnityMainThreadDispatcher.NativeFieldInfoPtr_field_Private_Static_Queue_1_Action_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, "KALOMKMJMAM");
		UnityMainThreadDispatcher.NativeFieldInfoPtr_field_Private_Static_UnityMainThreadDispatcher_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, "JOHCOGCAEAK");
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671692);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_Action_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671693);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671694);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671695);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Enqueue_Public_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671696);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671697);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671698);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_Action_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671699);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671700);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_IEnumerator_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671701);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671702);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671703);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671704);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671705);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671706);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671707);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671708);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671709);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671710);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671711);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_Action_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671712);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671713);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671714);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671715);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671716);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671717);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671718);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_IEnumerator_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671719);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671720);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671721);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Exists_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671722);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_Action_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671723);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_Action_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671724);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Instance_Public_Static_UnityMainThreadDispatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671725);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671726);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671727);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_IEnumerator_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671728);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671729);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671730);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671731);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671732);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_IEnumerator_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671733);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671734);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671735);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671736);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671737);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_IEnumerator_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671738);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671739);
		UnityMainThreadDispatcher.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671740);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671741);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671742);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671743);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671744);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Enqueue_Public_Void_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671746);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671747);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_Action_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671748);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671749);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671750);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671751);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671752);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671753);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671754);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671755);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671756);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671757);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671758);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671759);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671760);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671761);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671762);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671763);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671764);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671765);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Private_Void_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671766);
		UnityMainThreadDispatcher.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, 100671767);
	}

	// Token: 0x0600355E RID: 13662 RVA: 0x000057FC File Offset: 0x000039FC
	public UnityMainThreadDispatcher(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000A9E RID: 2718
	// (get) Token: 0x0600355F RID: 13663 RVA: 0x0011ECD4 File Offset: 0x0011CED4
	// (set) Token: 0x06003560 RID: 13664 RVA: 0x0011ECFF File Offset: 0x0011CEFF
	public unsafe static Queue<Action> field_Private_Static_Queue_1_Action_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(UnityMainThreadDispatcher.NativeFieldInfoPtr_field_Private_Static_Queue_1_Action_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<Action>>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(UnityMainThreadDispatcher.NativeFieldInfoPtr_field_Private_Static_Queue_1_Action_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000A9F RID: 2719
	// (get) Token: 0x06003561 RID: 13665 RVA: 0x0011ED14 File Offset: 0x0011CF14
	// (set) Token: 0x06003562 RID: 13666 RVA: 0x0011ED3F File Offset: 0x0011CF3F
	public unsafe static UnityMainThreadDispatcher field_Private_Static_UnityMainThreadDispatcher_0
	{
		get
		{
			IntPtr intPtr;
			IL2CPP.il2cpp_field_static_get_value(UnityMainThreadDispatcher.NativeFieldInfoPtr_field_Private_Static_UnityMainThreadDispatcher_0, (void*)(&intPtr));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityMainThreadDispatcher>(intPtr2) : null;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(UnityMainThreadDispatcher.NativeFieldInfoPtr_field_Private_Static_UnityMainThreadDispatcher_0, IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04002AFD RID: 11005
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Queue_1_Action_0;

	// Token: 0x04002AFE RID: 11006
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_UnityMainThreadDispatcher_0;

	// Token: 0x04002AFF RID: 11007
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

	// Token: 0x04002B00 RID: 11008
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Action_PDM_0;

	// Token: 0x04002B01 RID: 11009
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

	// Token: 0x04002B02 RID: 11010
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_0;

	// Token: 0x04002B03 RID: 11011
	private static readonly IntPtr NativeMethodInfoPtr_Enqueue_Public_Void_Action_0;

	// Token: 0x04002B04 RID: 11012
	private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

	// Token: 0x04002B05 RID: 11013
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_1;

	// Token: 0x04002B06 RID: 11014
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Action_PDM_1;

	// Token: 0x04002B07 RID: 11015
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

	// Token: 0x04002B08 RID: 11016
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_IEnumerator_PDM_0;

	// Token: 0x04002B09 RID: 11017
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

	// Token: 0x04002B0A RID: 11018
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_0;

	// Token: 0x04002B0B RID: 11019
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_1;

	// Token: 0x04002B0C RID: 11020
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_2;

	// Token: 0x04002B0D RID: 11021
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

	// Token: 0x04002B0E RID: 11022
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_2;

	// Token: 0x04002B0F RID: 11023
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

	// Token: 0x04002B10 RID: 11024
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

	// Token: 0x04002B11 RID: 11025
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

	// Token: 0x04002B12 RID: 11026
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

	// Token: 0x04002B13 RID: 11027
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Action_PDM_2;

	// Token: 0x04002B14 RID: 11028
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

	// Token: 0x04002B15 RID: 11029
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_0;

	// Token: 0x04002B16 RID: 11030
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_5;

	// Token: 0x04002B17 RID: 11031
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_3;

	// Token: 0x04002B18 RID: 11032
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_4;

	// Token: 0x04002B19 RID: 11033
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_3;

	// Token: 0x04002B1A RID: 11034
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_IEnumerator_PDM_1;

	// Token: 0x04002B1B RID: 11035
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_1;

	// Token: 0x04002B1C RID: 11036
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_4;

	// Token: 0x04002B1D RID: 11037
	private static readonly IntPtr NativeMethodInfoPtr_Exists_Public_Static_Boolean_0;

	// Token: 0x04002B1E RID: 11038
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Action_PDM_3;

	// Token: 0x04002B1F RID: 11039
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Action_PDM_4;

	// Token: 0x04002B20 RID: 11040
	private static readonly IntPtr NativeMethodInfoPtr_Instance_Public_Static_UnityMainThreadDispatcher_0;

	// Token: 0x04002B21 RID: 11041
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_5;

	// Token: 0x04002B22 RID: 11042
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_6;

	// Token: 0x04002B23 RID: 11043
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_IEnumerator_PDM_2;

	// Token: 0x04002B24 RID: 11044
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_5;

	// Token: 0x04002B25 RID: 11045
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_7;

	// Token: 0x04002B26 RID: 11046
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_2;

	// Token: 0x04002B27 RID: 11047
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_3;

	// Token: 0x04002B28 RID: 11048
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_IEnumerator_PDM_3;

	// Token: 0x04002B29 RID: 11049
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_6;

	// Token: 0x04002B2A RID: 11050
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

	// Token: 0x04002B2B RID: 11051
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_6;

	// Token: 0x04002B2C RID: 11052
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_8;

	// Token: 0x04002B2D RID: 11053
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_IEnumerator_PDM_4;

	// Token: 0x04002B2E RID: 11054
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x04002B2F RID: 11055
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04002B30 RID: 11056
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_7;

	// Token: 0x04002B31 RID: 11057
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_9;

	// Token: 0x04002B32 RID: 11058
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_8;

	// Token: 0x04002B33 RID: 11059
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_7;

	// Token: 0x04002B34 RID: 11060
	private static readonly IntPtr NativeMethodInfoPtr_Enqueue_Public_Void_IEnumerator_0;

	// Token: 0x04002B35 RID: 11061
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_4;

	// Token: 0x04002B36 RID: 11062
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Action_PDM_5;

	// Token: 0x04002B37 RID: 11063
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_5;

	// Token: 0x04002B38 RID: 11064
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_6;

	// Token: 0x04002B39 RID: 11065
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_7;

	// Token: 0x04002B3A RID: 11066
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_10;

	// Token: 0x04002B3B RID: 11067
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_8;

	// Token: 0x04002B3C RID: 11068
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_11;

	// Token: 0x04002B3D RID: 11069
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_9;

	// Token: 0x04002B3E RID: 11070
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_10;

	// Token: 0x04002B3F RID: 11071
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_9;

	// Token: 0x04002B40 RID: 11072
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_Action_PDM_10;

	// Token: 0x04002B41 RID: 11073
	private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

	// Token: 0x04002B42 RID: 11074
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Boolean_PDM_11;

	// Token: 0x04002B43 RID: 11075
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_12;

	// Token: 0x04002B44 RID: 11076
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_8;

	// Token: 0x04002B45 RID: 11077
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_13;

	// Token: 0x04002B46 RID: 11078
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_14;

	// Token: 0x04002B47 RID: 11079
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_UnityMainThreadDispatcher_PDM_9;

	// Token: 0x04002B48 RID: 11080
	private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_15;

	// Token: 0x04002B49 RID: 11081
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

	// Token: 0x0200011B RID: 283
	[ObfuscatedName("UnityMainThreadDispatcher/IJKCDBGFNDL")]
	public sealed class ObjectNPrivateSealedUnIEacUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06003563 RID: 13667 RVA: 0x0011ED54 File Offset: 0x0011CF54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128696, XrefRangeEnd = 128698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Internal_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003564 RID: 13668 RVA: 0x0011ED98 File Offset: 0x0011CF98
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedUnIEacUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003565 RID: 13669 RVA: 0x0011EDE4 File Offset: 0x0011CFE4
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedUnIEacUnique()
		{
			Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, "IJKCDBGFNDL");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique>.NativeClassPtr);
			UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique.NativeFieldInfoPtr_field_Public_UnityMainThreadDispatcher_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique>.NativeClassPtr, "<>4__this");
			UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique.NativeFieldInfoPtr_action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique>.NativeClassPtr, "action");
			UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique.NativeMethodInfoPtr_Method_Internal_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique>.NativeClassPtr, 100671768);
			UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique>.NativeClassPtr, 100671769);
		}

		// Token: 0x06003566 RID: 13670 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedUnIEacUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06003567 RID: 13671 RVA: 0x0011EE60 File Offset: 0x0011D060
		// (set) Token: 0x06003568 RID: 13672 RVA: 0x0011EE94 File Offset: 0x0011D094
		public unsafe UnityMainThreadDispatcher field_Public_UnityMainThreadDispatcher_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique.NativeFieldInfoPtr_field_Public_UnityMainThreadDispatcher_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityMainThreadDispatcher>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique.NativeFieldInfoPtr_field_Public_UnityMainThreadDispatcher_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06003569 RID: 13673 RVA: 0x0011EEBC File Offset: 0x0011D0BC
		// (set) Token: 0x0600356A RID: 13674 RVA: 0x0011EEF0 File Offset: 0x0011D0F0
		public unsafe IEnumerator action
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique.NativeFieldInfoPtr_action);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityMainThreadDispatcher.ObjectNPrivateSealedUnIEacUnique.NativeFieldInfoPtr_action), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002B4A RID: 11082
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_UnityMainThreadDispatcher_0;

		// Token: 0x04002B4B RID: 11083
		private static readonly IntPtr NativeFieldInfoPtr_action;

		// Token: 0x04002B4C RID: 11084
		private static readonly IntPtr NativeMethodInfoPtr_Method_Internal_Void_PDM_0;

		// Token: 0x04002B4D RID: 11085
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x0200011C RID: 284
	[ObfuscatedName("UnityMainThreadDispatcher/LCBEEJHMGJG")]
	public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique : global::Il2CppSystem.Object
	{
		// Token: 0x0600356B RID: 13675 RVA: 0x0011EF18 File Offset: 0x0011D118
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600356C RID: 13676 RVA: 0x0011EF78 File Offset: 0x0011D178
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600356D RID: 13677 RVA: 0x0011EFBC File Offset: 0x0011D1BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128698, XrefRangeEnd = 128699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x0600356E RID: 13678 RVA: 0x0011F00C File Offset: 0x0011D20C
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600356F RID: 13679 RVA: 0x0011F064 File Offset: 0x0011D264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 128699, XrefRangeEnd = 128705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06003570 RID: 13680 RVA: 0x0011F0A8 File Offset: 0x0011D2A8
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003571 RID: 13681 RVA: 0x0011F100 File Offset: 0x0011D300
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique()
		{
			Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityMainThreadDispatcher>.NativeClassPtr, "LCBEEJHMGJG");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique>.NativeClassPtr);
			UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique>.NativeClassPtr, "<>1__state");
			UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique>.NativeClassPtr, "<>2__current");
			UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeFieldInfoPtr_a = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique>.NativeClassPtr, "a");
			UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique>.NativeClassPtr, 100671770);
			UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique>.NativeClassPtr, 100671771);
			UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique>.NativeClassPtr, 100671772);
			UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique>.NativeClassPtr, 100671773);
			UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique>.NativeClassPtr, 100671774);
			UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique>.NativeClassPtr, 100671775);
		}

		// Token: 0x06003572 RID: 13682 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06003573 RID: 13683 RVA: 0x0011F1E0 File Offset: 0x0011D3E0
		// (set) Token: 0x06003574 RID: 13684 RVA: 0x0011F208 File Offset: 0x0011D408
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06003575 RID: 13685 RVA: 0x0011F22C File Offset: 0x0011D42C
		// (set) Token: 0x06003576 RID: 13686 RVA: 0x0011F260 File Offset: 0x0011D460
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06003577 RID: 13687 RVA: 0x0011F288 File Offset: 0x0011D488
		// (set) Token: 0x06003578 RID: 13688 RVA: 0x0011F2BC File Offset: 0x0011D4BC
		public unsafe Action a
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeFieldInfoPtr_a);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityMainThreadDispatcher.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObAcaObObUnique.NativeFieldInfoPtr_a), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002B4E RID: 11086
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04002B4F RID: 11087
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04002B50 RID: 11088
		private static readonly IntPtr NativeFieldInfoPtr_a;

		// Token: 0x04002B51 RID: 11089
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04002B52 RID: 11090
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04002B53 RID: 11091
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04002B54 RID: 11092
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04002B55 RID: 11093
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04002B56 RID: 11094
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
