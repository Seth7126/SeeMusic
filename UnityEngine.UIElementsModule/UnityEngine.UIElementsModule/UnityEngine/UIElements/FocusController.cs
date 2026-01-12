using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000031 RID: 49
	public class FocusController : Object
	{
		// Token: 0x06000229 RID: 553 RVA: 0x0000B810 File Offset: 0x00009A10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622340, RefRangeEnd = 622341, XrefRangeStart = 622331, XrefRangeEnd = 622340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FocusController(IFocusRing focusRing)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FocusController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(focusRing);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr__ctor_Public_Void_IFocusRing_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000B874 File Offset: 0x00009A74
		public unsafe IFocusRing focusRing
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_get_focusRing_Private_get_IFocusRing_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IFocusRing>(intPtr3) : null;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600022B RID: 555 RVA: 0x0000B8CC File Offset: 0x00009ACC
		public unsafe Focusable focusedElement
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622341, XrefRangeEnd = 622343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_get_focusedElement_Public_get_Focusable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr3) : null;
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000B924 File Offset: 0x00009B24
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 622360, RefRangeEnd = 622363, XrefRangeStart = 622343, XrefRangeEnd = 622360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsFocused(Focusable f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_IsFocused_Internal_Boolean_Focusable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000B98C File Offset: 0x00009B8C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 622391, RefRangeEnd = 622394, XrefRangeStart = 622363, XrefRangeEnd = 622391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Focusable GetRetargetedFocusedElement(VisualElement retargetAgainst)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(retargetAgainst);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_GetRetargetedFocusedElement_Internal_Focusable_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr3) : null;
			}
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000B9FC File Offset: 0x00009BFC
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 622396, RefRangeEnd = 622406, XrefRangeStart = 622394, XrefRangeEnd = 622396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Focusable GetLeafFocusedElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_GetLeafFocusedElement_Internal_Focusable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr3) : null;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000BA54 File Offset: 0x00009C54
		[CallerCount(0)]
		public unsafe bool IsLocalElement(Focusable f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_IsLocalElement_Private_Boolean_Focusable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000BABC File Offset: 0x00009CBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622406, XrefRangeEnd = 622409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPendingFocus(Focusable f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_IsPendingFocus_Internal_Boolean_Focusable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000BB24 File Offset: 0x00009D24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622409, XrefRangeEnd = 622411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFocusToLastFocusedElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_SetFocusToLastFocusedElement_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000BB68 File Offset: 0x00009D68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622411, XrefRangeEnd = 622414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BlurLastFocusedElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_BlurLastFocusedElement_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000BBAC File Offset: 0x00009DAC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 622427, RefRangeEnd = 622430, XrefRangeStart = 622414, XrefRangeEnd = 622427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoFocusChange(Focusable f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_DoFocusChange_Internal_Void_Focusable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000BC08 File Offset: 0x00009E08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622430, XrefRangeEnd = 622434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Focusable FocusNextInDirection(FocusChangeDirection direction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(direction);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_FocusNextInDirection_Internal_Focusable_FocusChangeDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr3) : null;
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000BC78 File Offset: 0x00009E78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 622443, RefRangeEnd = 622445, XrefRangeStart = 622434, XrefRangeEnd = 622443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AboutToReleaseFocus(Focusable focusable, Focusable willGiveFocusTo, FocusChangeDirection direction, DispatchMode dispatchMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(focusable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(willGiveFocusTo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(direction);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dispatchMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_AboutToReleaseFocus_Private_Void_Focusable_Focusable_FocusChangeDirection_DispatchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000BD14 File Offset: 0x00009F14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 622454, RefRangeEnd = 622456, XrefRangeStart = 622445, XrefRangeEnd = 622454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseFocus(Focusable focusable, Focusable willGiveFocusTo, FocusChangeDirection direction, DispatchMode dispatchMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(focusable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(willGiveFocusTo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(direction);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dispatchMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_ReleaseFocus_Private_Void_Focusable_Focusable_FocusChangeDirection_DispatchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000BDB0 File Offset: 0x00009FB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 622465, RefRangeEnd = 622467, XrefRangeStart = 622456, XrefRangeEnd = 622465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AboutToGrabFocus(Focusable focusable, Focusable willTakeFocusFrom, FocusChangeDirection direction, DispatchMode dispatchMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(focusable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(willTakeFocusFrom);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(direction);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dispatchMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_AboutToGrabFocus_Private_Void_Focusable_Focusable_FocusChangeDirection_DispatchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000BE4C File Offset: 0x0000A04C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622476, RefRangeEnd = 622477, XrefRangeStart = 622467, XrefRangeEnd = 622476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GrabFocus(Focusable focusable, Focusable willTakeFocusFrom, FocusChangeDirection direction, bool bIsFocusDelegated, DispatchMode dispatchMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(focusable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(willTakeFocusFrom);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(direction);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bIsFocusDelegated;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dispatchMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_GrabFocus_Private_Void_Focusable_Focusable_FocusChangeDirection_Boolean_DispatchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000BEFC File Offset: 0x0000A0FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 622484, RefRangeEnd = 622486, XrefRangeStart = 622477, XrefRangeEnd = 622484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Blur(Focusable focusable, bool bIsFocusDelegated = false, DispatchMode dispatchMode = DispatchMode.Default)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(focusable);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bIsFocusDelegated;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dispatchMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_Blur_Internal_Void_Focusable_Boolean_DispatchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000BF7C File Offset: 0x0000A17C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 622494, RefRangeEnd = 622496, XrefRangeStart = 622486, XrefRangeEnd = 622494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwitchFocus(Focusable newFocusedElement, bool bIsFocusDelegated = false, DispatchMode dispatchMode = DispatchMode.Default)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newFocusedElement);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bIsFocusDelegated;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dispatchMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_SwitchFocus_Internal_Void_Focusable_Boolean_DispatchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000BFFC File Offset: 0x0000A1FC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 622515, RefRangeEnd = 622518, XrefRangeStart = 622496, XrefRangeEnd = 622515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SwitchFocus(Focusable newFocusedElement, FocusChangeDirection direction, bool bIsFocusDelegated = false, DispatchMode dispatchMode = DispatchMode.Default)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newFocusedElement);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(direction);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bIsFocusDelegated;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dispatchMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_SwitchFocus_Internal_Void_Focusable_FocusChangeDirection_Boolean_DispatchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000C094 File Offset: 0x0000A294
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 622547, RefRangeEnd = 622550, XrefRangeStart = 622518, XrefRangeEnd = 622547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Focusable SwitchFocusOnEvent(EventBase e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_SwitchFocusOnEvent_Internal_Focusable_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr3) : null;
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000C104 File Offset: 0x0000A304
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622556, RefRangeEnd = 622557, XrefRangeStart = 622550, XrefRangeEnd = 622556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReevaluateFocus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_ReevaluateFocus_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000C148 File Offset: 0x0000A348
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 622565, RefRangeEnd = 622567, XrefRangeStart = 622557, XrefRangeEnd = 622565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetFocusableParentForPointerEvent(Focusable target, out Focusable effectiveTarget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_GetFocusableParentForPointerEvent_Internal_Boolean_Focusable_byref_Focusable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			effectiveTarget = ((intPtr4 == 0) ? null : new Focusable(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600023F RID: 575 RVA: 0x0000C1E0 File Offset: 0x0000A3E0
		// (set) Token: 0x06000240 RID: 576 RVA: 0x0000C230 File Offset: 0x0000A430
		public unsafe int imguiKeyboardControl
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 54349, RefRangeEnd = 54350, XrefRangeStart = 54349, XrefRangeEnd = 54350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_get_imguiKeyboardControl_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_set_imguiKeyboardControl_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000C284 File Offset: 0x0000A484
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622567, XrefRangeEnd = 622589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SyncIMGUIFocus(int imguiKeyboardControlID, Focusable imguiContainerHavingKeyboardControl, bool forceSwitch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref imguiKeyboardControlID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(imguiContainerHavingKeyboardControl);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceSwitch;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FocusController.NativeMethodInfoPtr_SyncIMGUIFocus_Internal_Void_Int32_Focusable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000C304 File Offset: 0x0000A504
		// Note: this type is marked as 'beforefieldinit'.
		static FocusController()
		{
			Il2CppClassPointerStore<FocusController>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "FocusController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FocusController>.NativeClassPtr);
			FocusController.NativeFieldInfoPtr_field_Private_IFocusRing_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusController>.NativeClassPtr, "<focusRing>k__BackingField");
			FocusController.NativeFieldInfoPtr_m_FocusedElements = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusController>.NativeClassPtr, "m_FocusedElements");
			FocusController.NativeFieldInfoPtr_m_LastFocusedElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusController>.NativeClassPtr, "m_LastFocusedElement");
			FocusController.NativeFieldInfoPtr_m_LastPendingFocusedElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusController>.NativeClassPtr, "m_LastPendingFocusedElement");
			FocusController.NativeFieldInfoPtr_m_PendingFocusCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusController>.NativeClassPtr, "m_PendingFocusCount");
			FocusController.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusController>.NativeClassPtr, "<imguiKeyboardControl>k__BackingField");
			FocusController.NativeMethodInfoPtr__ctor_Public_Void_IFocusRing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663525);
			FocusController.NativeMethodInfoPtr_get_focusRing_Private_get_IFocusRing_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663526);
			FocusController.NativeMethodInfoPtr_get_focusedElement_Public_get_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663527);
			FocusController.NativeMethodInfoPtr_IsFocused_Internal_Boolean_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663528);
			FocusController.NativeMethodInfoPtr_GetRetargetedFocusedElement_Internal_Focusable_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663529);
			FocusController.NativeMethodInfoPtr_GetLeafFocusedElement_Internal_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663530);
			FocusController.NativeMethodInfoPtr_IsLocalElement_Private_Boolean_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663531);
			FocusController.NativeMethodInfoPtr_IsPendingFocus_Internal_Boolean_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663532);
			FocusController.NativeMethodInfoPtr_SetFocusToLastFocusedElement_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663533);
			FocusController.NativeMethodInfoPtr_BlurLastFocusedElement_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663534);
			FocusController.NativeMethodInfoPtr_DoFocusChange_Internal_Void_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663535);
			FocusController.NativeMethodInfoPtr_FocusNextInDirection_Internal_Focusable_FocusChangeDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663536);
			FocusController.NativeMethodInfoPtr_AboutToReleaseFocus_Private_Void_Focusable_Focusable_FocusChangeDirection_DispatchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663537);
			FocusController.NativeMethodInfoPtr_ReleaseFocus_Private_Void_Focusable_Focusable_FocusChangeDirection_DispatchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663538);
			FocusController.NativeMethodInfoPtr_AboutToGrabFocus_Private_Void_Focusable_Focusable_FocusChangeDirection_DispatchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663539);
			FocusController.NativeMethodInfoPtr_GrabFocus_Private_Void_Focusable_Focusable_FocusChangeDirection_Boolean_DispatchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663540);
			FocusController.NativeMethodInfoPtr_Blur_Internal_Void_Focusable_Boolean_DispatchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663541);
			FocusController.NativeMethodInfoPtr_SwitchFocus_Internal_Void_Focusable_Boolean_DispatchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663542);
			FocusController.NativeMethodInfoPtr_SwitchFocus_Internal_Void_Focusable_FocusChangeDirection_Boolean_DispatchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663543);
			FocusController.NativeMethodInfoPtr_SwitchFocusOnEvent_Internal_Focusable_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663544);
			FocusController.NativeMethodInfoPtr_ReevaluateFocus_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663545);
			FocusController.NativeMethodInfoPtr_GetFocusableParentForPointerEvent_Internal_Boolean_Focusable_byref_Focusable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663546);
			FocusController.NativeMethodInfoPtr_get_imguiKeyboardControl_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663547);
			FocusController.NativeMethodInfoPtr_set_imguiKeyboardControl_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663548);
			FocusController.NativeMethodInfoPtr_SyncIMGUIFocus_Internal_Void_Int32_Focusable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FocusController>.NativeClassPtr, 100663549);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x000022B4 File Offset: 0x000004B4
		public FocusController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000C5A0 File Offset: 0x0000A7A0
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000C5D4 File Offset: 0x0000A7D4
		public unsafe IFocusRing field_Private_IFocusRing_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.NativeFieldInfoPtr_field_Private_IFocusRing_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IFocusRing>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.NativeFieldInfoPtr_field_Private_IFocusRing_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000C5FC File Offset: 0x0000A7FC
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000C630 File Offset: 0x0000A830
		public unsafe List<FocusController.FocusedElement> m_FocusedElements
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.NativeFieldInfoPtr_m_FocusedElements);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<FocusController.FocusedElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.NativeFieldInfoPtr_m_FocusedElements), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000C658 File Offset: 0x0000A858
		// (set) Token: 0x06000249 RID: 585 RVA: 0x0000C68C File Offset: 0x0000A88C
		public unsafe Focusable m_LastFocusedElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.NativeFieldInfoPtr_m_LastFocusedElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.NativeFieldInfoPtr_m_LastFocusedElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000C6B4 File Offset: 0x0000A8B4
		// (set) Token: 0x0600024B RID: 587 RVA: 0x0000C6E8 File Offset: 0x0000A8E8
		public unsafe Focusable m_LastPendingFocusedElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.NativeFieldInfoPtr_m_LastPendingFocusedElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.NativeFieldInfoPtr_m_LastPendingFocusedElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000C710 File Offset: 0x0000A910
		// (set) Token: 0x0600024D RID: 589 RVA: 0x0000C738 File Offset: 0x0000A938
		public unsafe int m_PendingFocusCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.NativeFieldInfoPtr_m_PendingFocusCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.NativeFieldInfoPtr_m_PendingFocusCount)) = value;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000C75C File Offset: 0x0000A95C
		// (set) Token: 0x0600024F RID: 591 RVA: 0x0000C784 File Offset: 0x0000A984
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000C7A5 File Offset: 0x0000A9A5
		public void ClearPendingFocusEvents()
		{
			this.m_PendingFocusCount = 0;
			this.m_LastPendingFocusedElement = null;
		}

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IFocusRing_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeFieldInfoPtr_m_FocusedElements;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeFieldInfoPtr_m_LastFocusedElement;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeFieldInfoPtr_m_LastPendingFocusedElement;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeFieldInfoPtr_m_PendingFocusCount;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IFocusRing_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr_get_focusRing_Private_get_IFocusRing_0;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr_get_focusedElement_Public_get_Focusable_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_IsFocused_Internal_Boolean_Focusable_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_GetRetargetedFocusedElement_Internal_Focusable_VisualElement_0;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_GetLeafFocusedElement_Internal_Focusable_0;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeMethodInfoPtr_IsLocalElement_Private_Boolean_Focusable_0;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeMethodInfoPtr_IsPendingFocus_Internal_Boolean_Focusable_0;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_SetFocusToLastFocusedElement_Internal_Void_0;

		// Token: 0x04000171 RID: 369
		private static readonly IntPtr NativeMethodInfoPtr_BlurLastFocusedElement_Internal_Void_0;

		// Token: 0x04000172 RID: 370
		private static readonly IntPtr NativeMethodInfoPtr_DoFocusChange_Internal_Void_Focusable_0;

		// Token: 0x04000173 RID: 371
		private static readonly IntPtr NativeMethodInfoPtr_FocusNextInDirection_Internal_Focusable_FocusChangeDirection_0;

		// Token: 0x04000174 RID: 372
		private static readonly IntPtr NativeMethodInfoPtr_AboutToReleaseFocus_Private_Void_Focusable_Focusable_FocusChangeDirection_DispatchMode_0;

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseFocus_Private_Void_Focusable_Focusable_FocusChangeDirection_DispatchMode_0;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeMethodInfoPtr_AboutToGrabFocus_Private_Void_Focusable_Focusable_FocusChangeDirection_DispatchMode_0;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeMethodInfoPtr_GrabFocus_Private_Void_Focusable_Focusable_FocusChangeDirection_Boolean_DispatchMode_0;

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeMethodInfoPtr_Blur_Internal_Void_Focusable_Boolean_DispatchMode_0;

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeMethodInfoPtr_SwitchFocus_Internal_Void_Focusable_Boolean_DispatchMode_0;

		// Token: 0x0400017A RID: 378
		private static readonly IntPtr NativeMethodInfoPtr_SwitchFocus_Internal_Void_Focusable_FocusChangeDirection_Boolean_DispatchMode_0;

		// Token: 0x0400017B RID: 379
		private static readonly IntPtr NativeMethodInfoPtr_SwitchFocusOnEvent_Internal_Focusable_EventBase_0;

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeMethodInfoPtr_ReevaluateFocus_Internal_Void_0;

		// Token: 0x0400017D RID: 381
		private static readonly IntPtr NativeMethodInfoPtr_GetFocusableParentForPointerEvent_Internal_Boolean_Focusable_byref_Focusable_0;

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeMethodInfoPtr_get_imguiKeyboardControl_Internal_get_Int32_0;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeMethodInfoPtr_set_imguiKeyboardControl_Internal_set_Void_Int32_0;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeMethodInfoPtr_SyncIMGUIFocus_Internal_Void_Int32_Focusable_Boolean_0;

		// Token: 0x02000032 RID: 50
		public sealed class FocusedElement : ValueType
		{
			// Token: 0x06000251 RID: 593 RVA: 0x0000C7B8 File Offset: 0x0000A9B8
			// Note: this type is marked as 'beforefieldinit'.
			static FocusedElement()
			{
				Il2CppClassPointerStore<FocusController.FocusedElement>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FocusController>.NativeClassPtr, "FocusedElement");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FocusController.FocusedElement>.NativeClassPtr);
				FocusController.FocusedElement.NativeFieldInfoPtr_m_SubTreeRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusController.FocusedElement>.NativeClassPtr, "m_SubTreeRoot");
				FocusController.FocusedElement.NativeFieldInfoPtr_m_FocusedElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FocusController.FocusedElement>.NativeClassPtr, "m_FocusedElement");
			}

			// Token: 0x06000252 RID: 594 RVA: 0x0000679C File Offset: 0x0000499C
			public FocusedElement(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000253 RID: 595 RVA: 0x0000C80B File Offset: 0x0000AA0B
			public FocusedElement()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FocusController.FocusedElement>.NativeClassPtr))
			{
			}

			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x06000254 RID: 596 RVA: 0x0000C820 File Offset: 0x0000AA20
			// (set) Token: 0x06000255 RID: 597 RVA: 0x0000C854 File Offset: 0x0000AA54
			public unsafe VisualElement m_SubTreeRoot
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.FocusedElement.NativeFieldInfoPtr_m_SubTreeRoot);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.FocusedElement.NativeFieldInfoPtr_m_SubTreeRoot), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x06000256 RID: 598 RVA: 0x0000C87C File Offset: 0x0000AA7C
			// (set) Token: 0x06000257 RID: 599 RVA: 0x0000C8B0 File Offset: 0x0000AAB0
			public unsafe Focusable m_FocusedElement
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.FocusedElement.NativeFieldInfoPtr_m_FocusedElement);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Focusable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FocusController.FocusedElement.NativeFieldInfoPtr_m_FocusedElement), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000181 RID: 385
			private static readonly IntPtr NativeFieldInfoPtr_m_SubTreeRoot;

			// Token: 0x04000182 RID: 386
			private static readonly IntPtr NativeFieldInfoPtr_m_FocusedElement;
		}
	}
}
