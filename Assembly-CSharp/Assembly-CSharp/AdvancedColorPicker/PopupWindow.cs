using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace AdvancedColorPicker
{
	// Token: 0x02000085 RID: 133
	public class PopupWindow : MonoBehaviour
	{
		// Token: 0x17000375 RID: 885
		// (get) Token: 0x0600163E RID: 5694 RVA: 0x0008240C File Offset: 0x0008060C
		public unsafe RectTransform prop_RectTransform_0
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 62048, XrefRangeEnd = 62050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_get_RectTransform_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
			}
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x00082464 File Offset: 0x00080664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 62050, XrefRangeEnd = 62052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x000824BC File Offset: 0x000806BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 62234, RefRangeEnd = 62235, XrefRangeStart = 62052, XrefRangeEnd = 62234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_0(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x0008254C File Offset: 0x0008074C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 62235, XrefRangeEnd = 62244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x00082590 File Offset: 0x00080790
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 62244, XrefRangeEnd = 62253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x000825D4 File Offset: 0x000807D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 62253, XrefRangeEnd = 62435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_1(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x00082664 File Offset: 0x00080864
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 62435, XrefRangeEnd = 62437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x000826BC File Offset: 0x000808BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 62620, RefRangeEnd = 62621, XrefRangeStart = 62437, XrefRangeEnd = 62620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_2(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_2, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x0008274C File Offset: 0x0008094C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 62621, XrefRangeEnd = 62623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x000827A4 File Offset: 0x000809A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 62623, XrefRangeEnd = 62625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x000827FC File Offset: 0x000809FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 62625, XrefRangeEnd = 62807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_3(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_3, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x0008288C File Offset: 0x00080A8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 62807, XrefRangeEnd = 62809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x000828E4 File Offset: 0x00080AE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 62809, XrefRangeEnd = 62991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_4(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_4, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x00082974 File Offset: 0x00080B74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 62991, XrefRangeEnd = 63173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_5(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_5, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x00082A04 File Offset: 0x00080C04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63173, XrefRangeEnd = 63182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x00082A48 File Offset: 0x00080C48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63182, XrefRangeEnd = 63191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x00082A8C File Offset: 0x00080C8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63191, XrefRangeEnd = 63200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x00082AD0 File Offset: 0x00080CD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63200, XrefRangeEnd = 63202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x00082B28 File Offset: 0x00080D28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 63385, RefRangeEnd = 63386, XrefRangeStart = 63202, XrefRangeEnd = 63385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_6(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_6, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00082BB8 File Offset: 0x00080DB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63386, XrefRangeEnd = 63388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x00082C10 File Offset: 0x00080E10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63388, XrefRangeEnd = 63390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x00082C68 File Offset: 0x00080E68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63390, XrefRangeEnd = 63399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x00082CAC File Offset: 0x00080EAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63399, XrefRangeEnd = 63581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_7(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_7, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x00082D3C File Offset: 0x00080F3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63581, XrefRangeEnd = 63583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x00082D94 File Offset: 0x00080F94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63583, XrefRangeEnd = 63585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x00082DEC File Offset: 0x00080FEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63585, XrefRangeEnd = 63587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_10()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x00082E44 File Offset: 0x00081044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63587, XrefRangeEnd = 63596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x00082E88 File Offset: 0x00081088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63596, XrefRangeEnd = 63778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_8(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_8, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x00082F18 File Offset: 0x00081118
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63778, XrefRangeEnd = 63787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x00082F5C File Offset: 0x0008115C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63787, XrefRangeEnd = 63789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_11()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x00082FB4 File Offset: 0x000811B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63789, XrefRangeEnd = 63798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x00082FF8 File Offset: 0x000811F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63798, XrefRangeEnd = 63980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_9(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_9, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x00083088 File Offset: 0x00081288
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63980, XrefRangeEnd = 63982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_12()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x000830E0 File Offset: 0x000812E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63982, XrefRangeEnd = 63991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x00083124 File Offset: 0x00081324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 63991, XrefRangeEnd = 64000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_10()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x00083168 File Offset: 0x00081368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64000, XrefRangeEnd = 64009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_11()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x000831AC File Offset: 0x000813AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64009, XrefRangeEnd = 64018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_12()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x000831F0 File Offset: 0x000813F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64018, XrefRangeEnd = 64027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_13()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x00083234 File Offset: 0x00081434
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 64209, RefRangeEnd = 64210, XrefRangeStart = 64027, XrefRangeEnd = 64209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_10(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_10, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x000832C4 File Offset: 0x000814C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64210, XrefRangeEnd = 64392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_11(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_11, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x00083354 File Offset: 0x00081554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64392, XrefRangeEnd = 64401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_14()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x00083398 File Offset: 0x00081598
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 64583, RefRangeEnd = 64584, XrefRangeStart = 64401, XrefRangeEnd = 64583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_12(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_12, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x00083428 File Offset: 0x00081628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64584, XrefRangeEnd = 64593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_15()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x0008346C File Offset: 0x0008166C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64593, XrefRangeEnd = 64595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_13()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600166A RID: 5738 RVA: 0x000834C4 File Offset: 0x000816C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64595, XrefRangeEnd = 64604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_16()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x00083508 File Offset: 0x00081708
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64604, XrefRangeEnd = 64606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_14()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600166C RID: 5740 RVA: 0x00083560 File Offset: 0x00081760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64606, XrefRangeEnd = 64615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_17()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x000835A4 File Offset: 0x000817A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64615, XrefRangeEnd = 64617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_15()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x000835FC File Offset: 0x000817FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64617, XrefRangeEnd = 64619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_16()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x00083654 File Offset: 0x00081854
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 64801, RefRangeEnd = 64803, XrefRangeStart = 64619, XrefRangeEnd = 64801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_13(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_13, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x000836E4 File Offset: 0x000818E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64803, XrefRangeEnd = 64805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_17()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001671 RID: 5745 RVA: 0x0008373C File Offset: 0x0008193C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64805, XrefRangeEnd = 64814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_18()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_18, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001672 RID: 5746 RVA: 0x00083780 File Offset: 0x00081980
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64814, XrefRangeEnd = 64816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_18()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_18, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001673 RID: 5747 RVA: 0x000837D8 File Offset: 0x000819D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64816, XrefRangeEnd = 64825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_19()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001674 RID: 5748 RVA: 0x0008381C File Offset: 0x00081A1C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PopupWindow()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001675 RID: 5749 RVA: 0x00083868 File Offset: 0x00081A68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64825, XrefRangeEnd = 64834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_20()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_20, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001676 RID: 5750 RVA: 0x000838AC File Offset: 0x00081AAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 64834, XrefRangeEnd = 65016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_14(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_14, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001677 RID: 5751 RVA: 0x0008393C File Offset: 0x00081B3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 65016, XrefRangeEnd = 65018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_19()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001678 RID: 5752 RVA: 0x00083994 File Offset: 0x00081B94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 65018, XrefRangeEnd = 65020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_20()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_20, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x000839EC File Offset: 0x00081BEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 65020, XrefRangeEnd = 65029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_21()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_21, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x00083A30 File Offset: 0x00081C30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 65029, XrefRangeEnd = 65211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_15(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_15, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x0600167B RID: 5755 RVA: 0x00083AC0 File Offset: 0x00081CC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 65393, RefRangeEnd = 65394, XrefRangeStart = 65211, XrefRangeEnd = 65393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_16(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_16, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x00083B50 File Offset: 0x00081D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 65394, XrefRangeEnd = 65403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_22()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_22, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x00083B94 File Offset: 0x00081D94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 65585, RefRangeEnd = 65586, XrefRangeStart = 65403, XrefRangeEnd = 65585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_17(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_17, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x0600167E RID: 5758 RVA: 0x00083C24 File Offset: 0x00081E24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 65586, XrefRangeEnd = 65588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_21()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_21, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600167F RID: 5759 RVA: 0x00083C7C File Offset: 0x00081E7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 65770, RefRangeEnd = 65771, XrefRangeStart = 65588, XrefRangeEnd = 65770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_18(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_18, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001680 RID: 5760 RVA: 0x00083D0C File Offset: 0x00081F0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 65771, XrefRangeEnd = 65953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_19(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_19, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x00083D9C File Offset: 0x00081F9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 65953, XrefRangeEnd = 65955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_22()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_22, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x00083DF4 File Offset: 0x00081FF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 65955, XrefRangeEnd = 65957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_23()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_23, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x00083E4C File Offset: 0x0008204C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 65957, XrefRangeEnd = 65966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_23()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_23, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001684 RID: 5764 RVA: 0x00083E90 File Offset: 0x00082090
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 66149, RefRangeEnd = 66151, XrefRangeStart = 65966, XrefRangeEnd = 66149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_20(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_20, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x00083F20 File Offset: 0x00082120
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 66333, RefRangeEnd = 66334, XrefRangeStart = 66151, XrefRangeEnd = 66333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_21(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_21, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001686 RID: 5766 RVA: 0x00083FB0 File Offset: 0x000821B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66334, XrefRangeEnd = 66343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_24()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_24, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001687 RID: 5767 RVA: 0x00083FF4 File Offset: 0x000821F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66343, XrefRangeEnd = 66345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_24()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_24, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x0008404C File Offset: 0x0008224C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66345, XrefRangeEnd = 66347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_25()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_25, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001689 RID: 5769 RVA: 0x000840A4 File Offset: 0x000822A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66347, XrefRangeEnd = 66356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_25()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_25, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600168A RID: 5770 RVA: 0x000840E8 File Offset: 0x000822E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66356, XrefRangeEnd = 66365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_26()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_26, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x0008412C File Offset: 0x0008232C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66365, XrefRangeEnd = 66374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_27()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_27, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600168C RID: 5772 RVA: 0x00084170 File Offset: 0x00082370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66374, XrefRangeEnd = 66376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_26()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_26, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600168D RID: 5773 RVA: 0x000841C8 File Offset: 0x000823C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66376, XrefRangeEnd = 66385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_28()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_28, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600168E RID: 5774 RVA: 0x0008420C File Offset: 0x0008240C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66385, XrefRangeEnd = 66387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_27()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_27, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600168F RID: 5775 RVA: 0x00084264 File Offset: 0x00082464
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66387, XrefRangeEnd = 66396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Close_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001690 RID: 5776 RVA: 0x000842A8 File Offset: 0x000824A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 66578, RefRangeEnd = 66579, XrefRangeStart = 66396, XrefRangeEnd = 66578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_22(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_22, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x00084338 File Offset: 0x00082538
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66579, XrefRangeEnd = 66581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_28()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_28, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001692 RID: 5778 RVA: 0x00084390 File Offset: 0x00082590
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 66763, RefRangeEnd = 66765, XrefRangeStart = 66581, XrefRangeEnd = 66763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_23(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_23, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x00084420 File Offset: 0x00082620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66765, XrefRangeEnd = 66774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_29()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_29, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001694 RID: 5780 RVA: 0x00084464 File Offset: 0x00082664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66774, XrefRangeEnd = 66776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_29()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_29, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x000844BC File Offset: 0x000826BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66776, XrefRangeEnd = 66778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_30()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_30, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x00084514 File Offset: 0x00082714
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66778, XrefRangeEnd = 66780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_31()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_31, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x0008456C File Offset: 0x0008276C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66780, XrefRangeEnd = 66782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_32, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x000845C4 File Offset: 0x000827C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 66782, XrefRangeEnd = 66791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_30()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_30, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001699 RID: 5785 RVA: 0x00084608 File Offset: 0x00082808
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 66974, RefRangeEnd = 66975, XrefRangeStart = 66791, XrefRangeEnd = 66974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Open(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Open_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x00084698 File Offset: 0x00082898
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 67157, RefRangeEnd = 67158, XrefRangeStart = 66975, XrefRangeEnd = 67157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_24(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_24, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x00084728 File Offset: 0x00082928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 67158, XrefRangeEnd = 67167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_31()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_31, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x0008476C File Offset: 0x0008296C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 67350, RefRangeEnd = 67352, XrefRangeStart = 67167, XrefRangeEnd = 67350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PopupWindow Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_25(RectTransform param_0, RectTransform param_1, PopupWindow param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_25, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PopupWindow>(intPtr3) : null;
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x000847FC File Offset: 0x000829FC
		// Note: this type is marked as 'beforefieldinit'.
		static PopupWindow()
		{
			Il2CppClassPointerStore<PopupWindow>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "AdvancedColorPicker", "PopupWindow");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr);
			PopupWindow.NativeFieldInfoPtr_createBlocker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, "createBlocker");
			PopupWindow.NativeFieldInfoPtr_field_Private_GameObject_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, "HBIDMMIOBJK");
			PopupWindow.NativeMethodInfoPtr_Method_Private_get_RectTransform_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667313);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667314);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667315);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667316);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667317);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667318);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667319);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667320);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667321);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667322);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667323);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667324);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667325);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667326);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667327);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667328);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667329);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667330);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667331);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667332);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667333);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667334);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667335);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667336);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667337);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667338);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667339);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667340);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667341);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667342);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667343);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667344);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667345);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667346);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667347);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667348);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667349);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667350);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667351);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667352);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667353);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667354);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667355);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667356);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667357);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667358);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667359);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667360);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667361);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667362);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667363);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667364);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667365);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667366);
			PopupWindow.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667367);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667368);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667369);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667370);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667371);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667372);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667373);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667374);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_22 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667375);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667376);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667377);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667378);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667379);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_22 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667380);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_23 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667381);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_23 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667382);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667383);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667384);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_24 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667385);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_24 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667386);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_25 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667387);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_25 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667388);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_26 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667389);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_27 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667390);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_26 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667391);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_28 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667392);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_27 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667393);
			PopupWindow.NativeMethodInfoPtr_Close_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667394);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_22 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667395);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_28 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667396);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_23 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667397);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_29 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667398);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_29 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667399);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_30 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667400);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_31 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667401);
			PopupWindow.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_32 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667402);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_30 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667403);
			PopupWindow.NativeMethodInfoPtr_Open_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667404);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_24 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667405);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Void_PDM_31 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667406);
			PopupWindow.NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_25 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, 100667407);
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x000057FC File Offset: 0x000039FC
		public PopupWindow(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x0600169F RID: 5791 RVA: 0x00084FC0 File Offset: 0x000831C0
		// (set) Token: 0x060016A0 RID: 5792 RVA: 0x00084FE8 File Offset: 0x000831E8
		public unsafe bool createBlocker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupWindow.NativeFieldInfoPtr_createBlocker);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupWindow.NativeFieldInfoPtr_createBlocker)) = value;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060016A1 RID: 5793 RVA: 0x0008500C File Offset: 0x0008320C
		// (set) Token: 0x060016A2 RID: 5794 RVA: 0x00085040 File Offset: 0x00083240
		public unsafe GameObject field_Private_GameObject_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupWindow.NativeFieldInfoPtr_field_Private_GameObject_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupWindow.NativeFieldInfoPtr_field_Private_GameObject_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001308 RID: 4872
		private static readonly IntPtr NativeFieldInfoPtr_createBlocker;

		// Token: 0x04001309 RID: 4873
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_GameObject_0;

		// Token: 0x0400130A RID: 4874
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_get_RectTransform_PDM_0;

		// Token: 0x0400130B RID: 4875
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_0;

		// Token: 0x0400130C RID: 4876
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_0;

		// Token: 0x0400130D RID: 4877
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

		// Token: 0x0400130E RID: 4878
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_1;

		// Token: 0x0400130F RID: 4879
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_1;

		// Token: 0x04001310 RID: 4880
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_1;

		// Token: 0x04001311 RID: 4881
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_2;

		// Token: 0x04001312 RID: 4882
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_2;

		// Token: 0x04001313 RID: 4883
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_3;

		// Token: 0x04001314 RID: 4884
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_3;

		// Token: 0x04001315 RID: 4885
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_4;

		// Token: 0x04001316 RID: 4886
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_4;

		// Token: 0x04001317 RID: 4887
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_5;

		// Token: 0x04001318 RID: 4888
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_2;

		// Token: 0x04001319 RID: 4889
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_3;

		// Token: 0x0400131A RID: 4890
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_4;

		// Token: 0x0400131B RID: 4891
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_5;

		// Token: 0x0400131C RID: 4892
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_6;

		// Token: 0x0400131D RID: 4893
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_6;

		// Token: 0x0400131E RID: 4894
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_7;

		// Token: 0x0400131F RID: 4895
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_5;

		// Token: 0x04001320 RID: 4896
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_7;

		// Token: 0x04001321 RID: 4897
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_8;

		// Token: 0x04001322 RID: 4898
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_9;

		// Token: 0x04001323 RID: 4899
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_10;

		// Token: 0x04001324 RID: 4900
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_6;

		// Token: 0x04001325 RID: 4901
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_8;

		// Token: 0x04001326 RID: 4902
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_7;

		// Token: 0x04001327 RID: 4903
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_11;

		// Token: 0x04001328 RID: 4904
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_8;

		// Token: 0x04001329 RID: 4905
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_9;

		// Token: 0x0400132A RID: 4906
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_12;

		// Token: 0x0400132B RID: 4907
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_9;

		// Token: 0x0400132C RID: 4908
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_10;

		// Token: 0x0400132D RID: 4909
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_11;

		// Token: 0x0400132E RID: 4910
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_12;

		// Token: 0x0400132F RID: 4911
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_13;

		// Token: 0x04001330 RID: 4912
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_10;

		// Token: 0x04001331 RID: 4913
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_11;

		// Token: 0x04001332 RID: 4914
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_14;

		// Token: 0x04001333 RID: 4915
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_12;

		// Token: 0x04001334 RID: 4916
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_15;

		// Token: 0x04001335 RID: 4917
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_13;

		// Token: 0x04001336 RID: 4918
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_16;

		// Token: 0x04001337 RID: 4919
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_14;

		// Token: 0x04001338 RID: 4920
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_17;

		// Token: 0x04001339 RID: 4921
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_15;

		// Token: 0x0400133A RID: 4922
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_16;

		// Token: 0x0400133B RID: 4923
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_13;

		// Token: 0x0400133C RID: 4924
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_17;

		// Token: 0x0400133D RID: 4925
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_18;

		// Token: 0x0400133E RID: 4926
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_18;

		// Token: 0x0400133F RID: 4927
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_19;

		// Token: 0x04001340 RID: 4928
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001341 RID: 4929
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_20;

		// Token: 0x04001342 RID: 4930
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_14;

		// Token: 0x04001343 RID: 4931
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_19;

		// Token: 0x04001344 RID: 4932
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_20;

		// Token: 0x04001345 RID: 4933
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_21;

		// Token: 0x04001346 RID: 4934
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_15;

		// Token: 0x04001347 RID: 4935
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_16;

		// Token: 0x04001348 RID: 4936
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_22;

		// Token: 0x04001349 RID: 4937
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_17;

		// Token: 0x0400134A RID: 4938
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_21;

		// Token: 0x0400134B RID: 4939
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_18;

		// Token: 0x0400134C RID: 4940
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_19;

		// Token: 0x0400134D RID: 4941
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_22;

		// Token: 0x0400134E RID: 4942
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_23;

		// Token: 0x0400134F RID: 4943
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_23;

		// Token: 0x04001350 RID: 4944
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_20;

		// Token: 0x04001351 RID: 4945
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_21;

		// Token: 0x04001352 RID: 4946
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_24;

		// Token: 0x04001353 RID: 4947
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_24;

		// Token: 0x04001354 RID: 4948
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_25;

		// Token: 0x04001355 RID: 4949
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_25;

		// Token: 0x04001356 RID: 4950
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_26;

		// Token: 0x04001357 RID: 4951
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_27;

		// Token: 0x04001358 RID: 4952
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_26;

		// Token: 0x04001359 RID: 4953
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_28;

		// Token: 0x0400135A RID: 4954
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_27;

		// Token: 0x0400135B RID: 4955
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Void_0;

		// Token: 0x0400135C RID: 4956
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_22;

		// Token: 0x0400135D RID: 4957
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_28;

		// Token: 0x0400135E RID: 4958
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_23;

		// Token: 0x0400135F RID: 4959
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_29;

		// Token: 0x04001360 RID: 4960
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_29;

		// Token: 0x04001361 RID: 4961
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_30;

		// Token: 0x04001362 RID: 4962
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_31;

		// Token: 0x04001363 RID: 4963
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_32;

		// Token: 0x04001364 RID: 4964
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_30;

		// Token: 0x04001365 RID: 4965
		private static readonly IntPtr NativeMethodInfoPtr_Open_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_0;

		// Token: 0x04001366 RID: 4966
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_24;

		// Token: 0x04001367 RID: 4967
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_31;

		// Token: 0x04001368 RID: 4968
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_PopupWindow_RectTransform_RectTransform_PopupWindow_PDM_25;

		// Token: 0x02000086 RID: 134
		[ObfuscatedName("AdvancedColorPicker.PopupWindow/JOHEACIPKEK")]
		public class ObjectNPrivateIComparer1ObfVeHCUnique : global::Il2CppSystem.Object
		{
			// Token: 0x060016A3 RID: 5795 RVA: 0x00085068 File Offset: 0x00083268
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 61862, XrefRangeEnd = 61867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_0(PopupWindow.ObjectNPrivateObOGVeBBUnique param_1, PopupWindow.ObjectNPrivateObOGVeBBUnique param_2)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060016A4 RID: 5796 RVA: 0x000850E8 File Offset: 0x000832E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 61867, XrefRangeEnd = 61869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_1(PopupWindow.ObjectNPrivateObOGVeBBUnique param_1, PopupWindow.ObjectNPrivateObOGVeBBUnique param_2)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060016A5 RID: 5797 RVA: 0x00085168 File Offset: 0x00083368
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 61869, XrefRangeEnd = 61873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_2(PopupWindow.ObjectNPrivateObOGVeBBUnique param_1, PopupWindow.ObjectNPrivateObOGVeBBUnique param_2)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060016A6 RID: 5798 RVA: 0x000851E8 File Offset: 0x000833E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 61873, XrefRangeEnd = 61877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_3(PopupWindow.ObjectNPrivateObOGVeBBUnique param_1, PopupWindow.ObjectNPrivateObOGVeBBUnique param_2)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060016A7 RID: 5799 RVA: 0x00085268 File Offset: 0x00083468
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 61877, XrefRangeEnd = 61882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_4(PopupWindow.ObjectNPrivateObOGVeBBUnique param_1, PopupWindow.ObjectNPrivateObOGVeBBUnique param_2)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060016A8 RID: 5800 RVA: 0x000852E8 File Offset: 0x000834E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 61882, XrefRangeEnd = 61884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_5(PopupWindow.ObjectNPrivateObOGVeBBUnique param_1, PopupWindow.ObjectNPrivateObOGVeBBUnique param_2)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060016A9 RID: 5801 RVA: 0x00085368 File Offset: 0x00083568
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 61884, XrefRangeEnd = 61888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Compare(PopupWindow.ObjectNPrivateObOGVeBBUnique param_1, PopupWindow.ObjectNPrivateObOGVeBBUnique param_2)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060016AA RID: 5802 RVA: 0x000853E8 File Offset: 0x000835E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 61888, XrefRangeEnd = 61890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_6(PopupWindow.ObjectNPrivateObOGVeBBUnique param_1, PopupWindow.ObjectNPrivateObOGVeBBUnique param_2)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060016AB RID: 5803 RVA: 0x00085468 File Offset: 0x00083668
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 61890, XrefRangeEnd = 61892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_7(PopupWindow.ObjectNPrivateObOGVeBBUnique param_1, PopupWindow.ObjectNPrivateObOGVeBBUnique param_2)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060016AC RID: 5804 RVA: 0x000854E8 File Offset: 0x000836E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 61892, XrefRangeEnd = 61893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_8(PopupWindow.ObjectNPrivateObOGVeBBUnique param_1, PopupWindow.ObjectNPrivateObOGVeBBUnique param_2)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060016AD RID: 5805 RVA: 0x00085568 File Offset: 0x00083768
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 61893, XrefRangeEnd = 61895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_9(PopupWindow.ObjectNPrivateObOGVeBBUnique param_1, PopupWindow.ObjectNPrivateObOGVeBBUnique param_2)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060016AE RID: 5806 RVA: 0x000855E8 File Offset: 0x000837E8
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 61896, RefRangeEnd = 61923, XrefRangeStart = 61895, XrefRangeEnd = 61896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateIComparer1ObfVeHCUnique(Vector2 param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr__ctor_Public_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060016AF RID: 5807 RVA: 0x00085648 File Offset: 0x00083848
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 61923, XrefRangeEnd = 61927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_10(PopupWindow.ObjectNPrivateObOGVeBBUnique param_1, PopupWindow.ObjectNPrivateObOGVeBBUnique param_2)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060016B0 RID: 5808 RVA: 0x000856C8 File Offset: 0x000838C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 61927, XrefRangeEnd = 61932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_11(PopupWindow.ObjectNPrivateObOGVeBBUnique param_1, PopupWindow.ObjectNPrivateObOGVeBBUnique param_2)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060016B1 RID: 5809 RVA: 0x00085748 File Offset: 0x00083948
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateIComparer1ObfVeHCUnique()
			{
				Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, "JOHEACIPKEK");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr);
				PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr, "HCENBLFHOFM");
				PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr, 100667408);
				PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr, 100667409);
				PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr, 100667410);
				PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr, 100667411);
				PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr, 100667412);
				PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr, 100667413);
				PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr, 100667414);
				PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr, 100667415);
				PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr, 100667416);
				PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr, 100667417);
				PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr, 100667418);
				PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr__ctor_Public_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr, 100667419);
				PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr, 100667420);
				PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique>.NativeClassPtr, 100667421);
			}

			// Token: 0x060016B2 RID: 5810 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectNPrivateIComparer1ObfVeHCUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000376 RID: 886
			// (get) Token: 0x060016B3 RID: 5811 RVA: 0x000858A0 File Offset: 0x00083AA0
			// (set) Token: 0x060016B4 RID: 5812 RVA: 0x000858C8 File Offset: 0x00083AC8
			public unsafe Vector2 field_Private_Vector2_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeFieldInfoPtr_field_Private_Vector2_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupWindow.ObjectNPrivateIComparer1ObfVeHCUnique.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
				}
			}

			// Token: 0x04001369 RID: 4969
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

			// Token: 0x0400136A RID: 4970
			private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_0;

			// Token: 0x0400136B RID: 4971
			private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_1;

			// Token: 0x0400136C RID: 4972
			private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_2;

			// Token: 0x0400136D RID: 4973
			private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_3;

			// Token: 0x0400136E RID: 4974
			private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_4;

			// Token: 0x0400136F RID: 4975
			private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_5;

			// Token: 0x04001370 RID: 4976
			private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_12;

			// Token: 0x04001371 RID: 4977
			private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_6;

			// Token: 0x04001372 RID: 4978
			private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_7;

			// Token: 0x04001373 RID: 4979
			private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_8;

			// Token: 0x04001374 RID: 4980
			private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_9;

			// Token: 0x04001375 RID: 4981
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector2_0;

			// Token: 0x04001376 RID: 4982
			private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_10;

			// Token: 0x04001377 RID: 4983
			private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Int32_ObjectNPrivateObOGVeBBUnique_ObjectNPrivateObOGVeBBUnique_11;
		}

		// Token: 0x02000087 RID: 135
		[ObfuscatedName("AdvancedColorPicker.PopupWindow/GNCJGGFNIMK")]
		public class ObjectNPrivateObOGVeBBUnique : global::Il2CppSystem.Object
		{
			// Token: 0x060016B5 RID: 5813 RVA: 0x000858EC File Offset: 0x00083AEC
			[CallerCount(108)]
			[CachedScanResults(RefRangeStart = 61933, RefRangeEnd = 62041, XrefRangeStart = 61932, XrefRangeEnd = 61933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateObOGVeBBUnique(PopupWindow.EnumNPublicSealedvaLeAbRiBe5vUnique param_1, Vector2 param_2)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateObOGVeBBUnique>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupWindow.ObjectNPrivateObOGVeBBUnique.NativeMethodInfoPtr__ctor_Public_Void_EnumNPublicSealedvaLeAbRiBe5vUnique_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060016B6 RID: 5814 RVA: 0x0008595C File Offset: 0x00083B5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 62041, XrefRangeEnd = 62048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PopupWindow.ObjectNPrivateObOGVeBBUnique.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060016B7 RID: 5815 RVA: 0x000859B4 File Offset: 0x00083BB4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateObOGVeBBUnique()
			{
				Il2CppClassPointerStore<PopupWindow.ObjectNPrivateObOGVeBBUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PopupWindow>.NativeClassPtr, "GNCJGGFNIMK");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateObOGVeBBUnique>.NativeClassPtr);
				PopupWindow.ObjectNPrivateObOGVeBBUnique.NativeFieldInfoPtr_field_Public_EnumNPublicSealedvaLeAbRiBe5vUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateObOGVeBBUnique>.NativeClassPtr, "OGNDGCIHGEA");
				PopupWindow.ObjectNPrivateObOGVeBBUnique.NativeFieldInfoPtr_field_Public_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateObOGVeBBUnique>.NativeClassPtr, "BBBOEPIDMHK");
				PopupWindow.ObjectNPrivateObOGVeBBUnique.NativeMethodInfoPtr__ctor_Public_Void_EnumNPublicSealedvaLeAbRiBe5vUnique_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateObOGVeBBUnique>.NativeClassPtr, 100667422);
				PopupWindow.ObjectNPrivateObOGVeBBUnique.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupWindow.ObjectNPrivateObOGVeBBUnique>.NativeClassPtr, 100667423);
			}

			// Token: 0x060016B8 RID: 5816 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectNPrivateObOGVeBBUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000377 RID: 887
			// (get) Token: 0x060016B9 RID: 5817 RVA: 0x00085A30 File Offset: 0x00083C30
			// (set) Token: 0x060016BA RID: 5818 RVA: 0x00085A58 File Offset: 0x00083C58
			public unsafe PopupWindow.EnumNPublicSealedvaLeAbRiBe5vUnique field_Public_EnumNPublicSealedvaLeAbRiBe5vUnique_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupWindow.ObjectNPrivateObOGVeBBUnique.NativeFieldInfoPtr_field_Public_EnumNPublicSealedvaLeAbRiBe5vUnique_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupWindow.ObjectNPrivateObOGVeBBUnique.NativeFieldInfoPtr_field_Public_EnumNPublicSealedvaLeAbRiBe5vUnique_0)) = value;
				}
			}

			// Token: 0x17000378 RID: 888
			// (get) Token: 0x060016BB RID: 5819 RVA: 0x00085A7C File Offset: 0x00083C7C
			// (set) Token: 0x060016BC RID: 5820 RVA: 0x00085AA4 File Offset: 0x00083CA4
			public unsafe Vector2 field_Public_Vector2_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupWindow.ObjectNPrivateObOGVeBBUnique.NativeFieldInfoPtr_field_Public_Vector2_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupWindow.ObjectNPrivateObOGVeBBUnique.NativeFieldInfoPtr_field_Public_Vector2_0)) = value;
				}
			}

			// Token: 0x04001378 RID: 4984
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_EnumNPublicSealedvaLeAbRiBe5vUnique_0;

			// Token: 0x04001379 RID: 4985
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Vector2_0;

			// Token: 0x0400137A RID: 4986
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EnumNPublicSealedvaLeAbRiBe5vUnique_Vector2_0;

			// Token: 0x0400137B RID: 4987
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
		}

		// Token: 0x02000088 RID: 136
		[ObfuscatedName("AdvancedColorPicker.PopupWindow/OGAPCHJFEBJ")]
		public enum EnumNPublicSealedvaLeAbRiBe5vUnique
		{
			// Token: 0x0400137D RID: 4989
			Left,
			// Token: 0x0400137E RID: 4990
			Above,
			// Token: 0x0400137F RID: 4991
			Right,
			// Token: 0x04001380 RID: 4992
			Below
		}
	}
}
