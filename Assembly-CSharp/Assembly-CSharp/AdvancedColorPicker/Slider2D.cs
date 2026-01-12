using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AdvancedColorPicker
{
	// Token: 0x020001ED RID: 493
	public class Slider2D : Selectable
	{
		// Token: 0x0600582F RID: 22575 RVA: 0x001DE994 File Offset: 0x001DCB94
		[CallerCount(0)]
		public unsafe float Method_Private_Single_Int32_PDM_0(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Single_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005830 RID: 22576 RVA: 0x001DE9F8 File Offset: 0x001DCBF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210604, XrefRangeEnd = 210608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnPointerUp(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_OnPointerUp_Public_Virtual_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005831 RID: 22577 RVA: 0x001DEA5C File Offset: 0x001DCC5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210608, XrefRangeEnd = 210609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_New_Void_PointerEventData_0(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005832 RID: 22578 RVA: 0x001DEAC0 File Offset: 0x001DCCC0
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005833 RID: 22579 RVA: 0x001DEB10 File Offset: 0x001DCD10
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005834 RID: 22580 RVA: 0x001DEB60 File Offset: 0x001DCD60
		[CallerCount(0)]
		public unsafe float Method_Public_Single_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x06005835 RID: 22581 RVA: 0x001DEBB0 File Offset: 0x001DCDB0
		// (set) Token: 0x060058C4 RID: 22724 RVA: 0x001E1D7C File Offset: 0x001DFF7C
		public unsafe virtual float prop_Single_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_get_valueX_Public_Virtual_New_get_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_set_valueX_Public_Virtual_New_set_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06005836 RID: 22582 RVA: 0x001DEC0C File Offset: 0x001DCE0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Transform UnityEngine_UI_ICanvasElement_get_transform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_UnityEngine_UI_ICanvasElement_get_transform_Private_Virtual_Final_New_Transform_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x06005837 RID: 22583 RVA: 0x001DEC64 File Offset: 0x001DCE64
		// (set) Token: 0x0600587F RID: 22655 RVA: 0x001E0564 File Offset: 0x001DE764
		public unsafe float prop_Single_1
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 210610, RefRangeEnd = 210613, XrefRangeStart = 210609, XrefRangeEnd = 210610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_get_normalizedValueX_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 210800, RefRangeEnd = 210805, XrefRangeStart = 210800, XrefRangeEnd = 210805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_set_normalizedValueX_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06005838 RID: 22584 RVA: 0x001DECB4 File Offset: 0x001DCEB4
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Single_0(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005839 RID: 22585 RVA: 0x001DED08 File Offset: 0x001DCF08
		[CallerCount(0)]
		public unsafe Vector2 Method_Public_Vector2_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600583A RID: 22586 RVA: 0x001DED58 File Offset: 0x001DCF58
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_New_Void_CanvasUpdate_0(CanvasUpdate param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600583B RID: 22587 RVA: 0x001DEDB8 File Offset: 0x001DCFB8
		[CallerCount(0)]
		public unsafe bool Method_Private_Boolean_PointerEventData_PDM_0(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x0600583C RID: 22588 RVA: 0x001DEE20 File Offset: 0x001DD020
		// (set) Token: 0x060058C0 RID: 22720 RVA: 0x001E1C30 File Offset: 0x001DFE30
		public unsafe Vector2 prop_Vector2_1
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_get_maxValue_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211077, XrefRangeEnd = 211081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_set_maxValue_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600583D RID: 22589 RVA: 0x001DEE70 File Offset: 0x001DD070
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 210635, RefRangeEnd = 210653, XrefRangeStart = 210613, XrefRangeEnd = 210635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600583E RID: 22590 RVA: 0x001DEEB4 File Offset: 0x001DD0B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210653, XrefRangeEnd = 210671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnMove(AxisEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_OnMove_Public_Virtual_Void_AxisEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x060058B0 RID: 22704 RVA: 0x001E1690 File Offset: 0x001DF890
		// (set) Token: 0x0600583F RID: 22591 RVA: 0x001DEF18 File Offset: 0x001DD118
		public unsafe Slider2D.Slider2DEvent prop_Slider2DEvent_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_get_onValueChanged_Public_get_Slider2DEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Slider2D.Slider2DEvent>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210671, XrefRangeEnd = 210672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_set_onValueChanged_Public_set_Void_Slider2DEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06005840 RID: 22592 RVA: 0x001DEF74 File Offset: 0x001DD174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210672, XrefRangeEnd = 210676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_0(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005841 RID: 22593 RVA: 0x001DEFC8 File Offset: 0x001DD1C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210676, XrefRangeEnd = 210682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Protected_Virtual_New_Void_Single_Boolean_0(float param_1, bool param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005842 RID: 22594 RVA: 0x001DF03C File Offset: 0x001DD23C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210682, XrefRangeEnd = 210686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_1(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005843 RID: 22595 RVA: 0x001DF090 File Offset: 0x001DD290
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void LayoutComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_LayoutComplete_Public_Virtual_New_Void_3), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005844 RID: 22596 RVA: 0x001DF0E0 File Offset: 0x001DD2E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210686, XrefRangeEnd = 210704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Slider2D()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Slider2D>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005845 RID: 22597 RVA: 0x001DF12C File Offset: 0x001DD32C
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x0600587D RID: 22653 RVA: 0x001E04C4 File Offset: 0x001DE6C4
		// (set) Token: 0x06005846 RID: 22598 RVA: 0x001DF17C File Offset: 0x001DD37C
		public unsafe float prop_Single_3
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 210889, RefRangeEnd = 210893, XrefRangeStart = 210887, XrefRangeEnd = 210889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_get_normalizedValueY_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 210705, RefRangeEnd = 210709, XrefRangeStart = 210704, XrefRangeEnd = 210705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_set_normalizedValueY_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06005847 RID: 22599 RVA: 0x001DF1D0 File Offset: 0x001DD3D0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_New_Void_CanvasUpdate_1(CanvasUpdate param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005848 RID: 22600 RVA: 0x001DF230 File Offset: 0x001DD430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210709, XrefRangeEnd = 210713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Vector2_PDM_0(Vector2 param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005849 RID: 22601 RVA: 0x001DF284 File Offset: 0x001DD484
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_0(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600584A RID: 22602 RVA: 0x001DF2D8 File Offset: 0x001DD4D8
		[CallerCount(0)]
		public unsafe float Method_Public_Single_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Single_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600584B RID: 22603 RVA: 0x001DF328 File Offset: 0x001DD528
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Transform Method_Private_Virtual_Final_New_Transform_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x0600584C RID: 22604 RVA: 0x001DF380 File Offset: 0x001DD580
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210713, XrefRangeEnd = 210715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600584D RID: 22605 RVA: 0x001DF3D0 File Offset: 0x001DD5D0
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Single_PDM_0(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x06005864 RID: 22628 RVA: 0x001DFC1C File Offset: 0x001DDE1C
		// (set) Token: 0x0600584E RID: 22606 RVA: 0x001DF424 File Offset: 0x001DD624
		public unsafe bool prop_Boolean_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_get_wholeNumbers_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210715, XrefRangeEnd = 210719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_set_wholeNumbers_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600584F RID: 22607 RVA: 0x001DF478 File Offset: 0x001DD678
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005850 RID: 22608 RVA: 0x001DF4C8 File Offset: 0x001DD6C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210719, XrefRangeEnd = 210740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Protected_Virtual_New_Void_PointerEventData_Camera_0(PointerEventData param_1, Camera param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005851 RID: 22609 RVA: 0x001DF544 File Offset: 0x001DD744
		[CallerCount(0)]
		public unsafe void Method_Public_Void_Single_PDM_0(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005852 RID: 22610 RVA: 0x001DF598 File Offset: 0x001DD798
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_New_Void_CanvasUpdate_2(CanvasUpdate param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_2), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005853 RID: 22611 RVA: 0x001DF5F8 File Offset: 0x001DD7F8
		[CallerCount(0)]
		public unsafe RectTransform Method_Public_RectTransform_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06005854 RID: 22612 RVA: 0x001DF650 File Offset: 0x001DD850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210740, XrefRangeEnd = 210746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Protected_Virtual_New_Void_Single_Boolean_1(float param_1, bool param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005855 RID: 22613 RVA: 0x001DF6C4 File Offset: 0x001DD8C4
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005856 RID: 22614 RVA: 0x001DF714 File Offset: 0x001DD914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210746, XrefRangeEnd = 210750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_2(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005857 RID: 22615 RVA: 0x001DF768 File Offset: 0x001DD968
		[CallerCount(0)]
		public unsafe float Method_Private_Single_Int32_PDM_1(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Single_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005858 RID: 22616 RVA: 0x001DF7CC File Offset: 0x001DD9CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210750, XrefRangeEnd = 210771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Protected_Virtual_New_Void_PointerEventData_Camera_1(PointerEventData param_1, Camera param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005859 RID: 22617 RVA: 0x001DF848 File Offset: 0x001DDA48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210771, XrefRangeEnd = 210773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnRectTransformDimensionsChange()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_OnRectTransformDimensionsChange_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600585A RID: 22618 RVA: 0x001DF898 File Offset: 0x001DDA98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 210773, RefRangeEnd = 210774, XrefRangeStart = 210773, XrefRangeEnd = 210773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Single_1(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600585B RID: 22619 RVA: 0x001DF8EC File Offset: 0x001DDAEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 210776, RefRangeEnd = 210778, XrefRangeStart = 210774, XrefRangeEnd = 210776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Single_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600585C RID: 22620 RVA: 0x001DF93C File Offset: 0x001DDB3C
		[CallerCount(0)]
		public unsafe virtual void OnInitializePotentialDrag(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_OnInitializePotentialDrag_Public_Virtual_New_Void_PointerEventData_3), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600585D RID: 22621 RVA: 0x001DF9A0 File Offset: 0x001DDBA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210778, XrefRangeEnd = 210782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_3(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600585E RID: 22622 RVA: 0x001DF9F4 File Offset: 0x001DDBF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210782, XrefRangeEnd = 210785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Protected_Single_Single_Int32_PDM_0(float param_1, int param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Protected_Single_Single_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600585F RID: 22623 RVA: 0x001DFA6C File Offset: 0x001DDC6C
		[CallerCount(0)]
		public unsafe float Method_Private_Single_Int32_PDM_2(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Single_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x06005860 RID: 22624 RVA: 0x001DFAD0 File Offset: 0x001DDCD0
		// (set) Token: 0x060058B9 RID: 22713 RVA: 0x001E19B4 File Offset: 0x001DFBB4
		public unsafe float prop_Single_2
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_get_valueY_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 210773, RefRangeEnd = 210774, XrefRangeStart = 210773, XrefRangeEnd = 210774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_set_valueY_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06005861 RID: 22625 RVA: 0x001DFB20 File Offset: 0x001DDD20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210785, XrefRangeEnd = 210791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005862 RID: 22626 RVA: 0x001DFB64 File Offset: 0x001DDD64
		[CallerCount(0)]
		public unsafe bool Method_Private_Boolean_PointerEventData_PDM_1(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005863 RID: 22627 RVA: 0x001DFBCC File Offset: 0x001DDDCC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GraphicUpdateComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_GraphicUpdateComplete_Public_Virtual_New_Void_3), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005865 RID: 22629 RVA: 0x001DFC6C File Offset: 0x001DDE6C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 210792, RefRangeEnd = 210795, XrefRangeStart = 210791, XrefRangeEnd = 210792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Single_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005866 RID: 22630 RVA: 0x001DFCBC File Offset: 0x001DDEBC
		[CallerCount(0)]
		public unsafe Slider2D.Slider2DEvent Method_Public_Slider2DEvent_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Slider2DEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Slider2D.Slider2DEvent>(intPtr3) : null;
		}

		// Token: 0x06005867 RID: 22631 RVA: 0x001DFD14 File Offset: 0x001DDF14
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Single_PDM_1(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005868 RID: 22632 RVA: 0x001DFD68 File Offset: 0x001DDF68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210795, XrefRangeEnd = 210799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_4(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005869 RID: 22633 RVA: 0x001DFDBC File Offset: 0x001DDFBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Protected_Single_Single_Int32_PDM_1(float param_1, int param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Protected_Single_Single_Int32_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600586A RID: 22634 RVA: 0x001DFE34 File Offset: 0x001DE034
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 210773, RefRangeEnd = 210774, XrefRangeStart = 210773, XrefRangeEnd = 210774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_1(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600586B RID: 22635 RVA: 0x001DFE88 File Offset: 0x001DE088
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 210800, RefRangeEnd = 210805, XrefRangeStart = 210799, XrefRangeEnd = 210800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_2(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600586C RID: 22636 RVA: 0x001DFEDC File Offset: 0x001DE0DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210805, XrefRangeEnd = 210806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_New_Void_PointerEventData_1(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x060058A1 RID: 22689 RVA: 0x001E1164 File Offset: 0x001DF364
		// (set) Token: 0x0600586D RID: 22637 RVA: 0x001DFF40 File Offset: 0x001DE140
		public unsafe RectTransform prop_RectTransform_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_get_handleRect_Public_get_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210806, XrefRangeEnd = 210811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_set_handleRect_Public_set_Void_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600586E RID: 22638 RVA: 0x001DFF9C File Offset: 0x001DE19C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 210838, RefRangeEnd = 210846, XrefRangeStart = 210811, XrefRangeEnd = 210838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600586F RID: 22639 RVA: 0x001DFFE0 File Offset: 0x001DE1E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210846, XrefRangeEnd = 210850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Vector2_PDM_1(Vector2 param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005870 RID: 22640 RVA: 0x001E0034 File Offset: 0x001DE234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Transform Method_Private_Virtual_Final_New_Transform_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_Transform_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x06005871 RID: 22641 RVA: 0x001E008C File Offset: 0x001DE28C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210850, XrefRangeEnd = 210856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005872 RID: 22642 RVA: 0x001E00D0 File Offset: 0x001DE2D0
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005873 RID: 22643 RVA: 0x001E0120 File Offset: 0x001DE320
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210856, XrefRangeEnd = 210860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_5(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005874 RID: 22644 RVA: 0x001E0174 File Offset: 0x001DE374
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210860, XrefRangeEnd = 210881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Protected_Virtual_New_Void_PointerEventData_Camera_2(PointerEventData param_1, Camera param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_2), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005875 RID: 22645 RVA: 0x001E01F0 File Offset: 0x001DE3F0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Rebuild(CanvasUpdate param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Rebuild_Public_Virtual_New_Void_CanvasUpdate_6), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005876 RID: 22646 RVA: 0x001E0250 File Offset: 0x001DE450
		[CallerCount(0)]
		public unsafe bool Method_Private_Boolean_PointerEventData_PDM_2(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005877 RID: 22647 RVA: 0x001E02B8 File Offset: 0x001DE4B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210881, XrefRangeEnd = 210885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_6(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005878 RID: 22648 RVA: 0x001E030C File Offset: 0x001DE50C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210885, XrefRangeEnd = 210887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005879 RID: 22649 RVA: 0x001E035C File Offset: 0x001DE55C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_New_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600587A RID: 22650 RVA: 0x001E03AC File Offset: 0x001DE5AC
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600587B RID: 22651 RVA: 0x001E03FC File Offset: 0x001DE5FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Protected_Single_Single_Int32_PDM_2(float param_1, int param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Protected_Single_Single_Int32_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x0600587C RID: 22652 RVA: 0x001E0474 File Offset: 0x001DE674
		// (set) Token: 0x060058B1 RID: 22705 RVA: 0x001E16E8 File Offset: 0x001DF8E8
		public unsafe bool prop_Boolean_2
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_get_InverseY_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211055, XrefRangeEnd = 211059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_set_InverseY_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600587E RID: 22654 RVA: 0x001E0514 File Offset: 0x001DE714
		[CallerCount(0)]
		public unsafe Vector2 Method_Public_Vector2_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Vector2_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005880 RID: 22656 RVA: 0x001E05B8 File Offset: 0x001DE7B8
		[CallerCount(0)]
		public unsafe virtual float Method_Public_Virtual_New_Single_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005881 RID: 22657 RVA: 0x001E0614 File Offset: 0x001DE814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210893, XrefRangeEnd = 210894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_PDM_1(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005882 RID: 22658 RVA: 0x001E0668 File Offset: 0x001DE868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210894, XrefRangeEnd = 210900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Protected_Virtual_New_Void_Single_Boolean_2(float param_1, bool param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_2), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005883 RID: 22659 RVA: 0x001E06DC File Offset: 0x001DE8DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210900, XrefRangeEnd = 210904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_7(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005884 RID: 22660 RVA: 0x001E0730 File Offset: 0x001DE930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210904, XrefRangeEnd = 210905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_PDM_2(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005885 RID: 22661 RVA: 0x001E0784 File Offset: 0x001DE984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210905, XrefRangeEnd = 210909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_8(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005886 RID: 22662 RVA: 0x001E07D8 File Offset: 0x001DE9D8
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Single_PDM_2(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005887 RID: 22663 RVA: 0x001E082C File Offset: 0x001DEA2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Protected_Single_Single_Int32_PDM_3(float param_1, int param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Protected_Single_Single_Int32_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005888 RID: 22664 RVA: 0x001E08A4 File Offset: 0x001DEAA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210909, XrefRangeEnd = 210913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_9(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005889 RID: 22665 RVA: 0x001E08F8 File Offset: 0x001DEAF8
		[CallerCount(0)]
		public unsafe Vector2 Method_Public_Vector2_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Vector2_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600588A RID: 22666 RVA: 0x001E0948 File Offset: 0x001DEB48
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_New_Void_CanvasUpdate_3(CanvasUpdate param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_3), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600588B RID: 22667 RVA: 0x001E09A8 File Offset: 0x001DEBA8
		[CallerCount(0)]
		public unsafe Vector2 Method_Public_Vector2_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Vector2_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600588C RID: 22668 RVA: 0x001E09F8 File Offset: 0x001DEBF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210913, XrefRangeEnd = 210917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Vector2_PDM_2(Vector2 param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600588D RID: 22669 RVA: 0x001E0A4C File Offset: 0x001DEC4C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 210800, RefRangeEnd = 210805, XrefRangeStart = 210800, XrefRangeEnd = 210805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_3(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600588E RID: 22670 RVA: 0x001E0AA0 File Offset: 0x001DECA0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_New_Void_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600588F RID: 22671 RVA: 0x001E0AF0 File Offset: 0x001DECF0
		[CallerCount(0)]
		public unsafe bool Method_Private_Boolean_PointerEventData_PDM_3(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005890 RID: 22672 RVA: 0x001E0B58 File Offset: 0x001DED58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210917, XrefRangeEnd = 210938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Protected_Virtual_New_Void_PointerEventData_Camera_3(PointerEventData param_1, Camera param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_3), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005891 RID: 22673 RVA: 0x001E0BD4 File Offset: 0x001DEDD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210938, XrefRangeEnd = 210942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Vector2_PDM_3(Vector2 param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005892 RID: 22674 RVA: 0x001E0C28 File Offset: 0x001DEE28
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_New_Void_CanvasUpdate_4(CanvasUpdate param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_4), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x06005893 RID: 22675 RVA: 0x001E0C88 File Offset: 0x001DEE88
		// (set) Token: 0x0600589F RID: 22687 RVA: 0x001E10BC File Offset: 0x001DF2BC
		public unsafe Vector2 prop_Vector2_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_get_minValue_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211011, XrefRangeEnd = 211015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_set_minValue_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06005894 RID: 22676 RVA: 0x001E0CD8 File Offset: 0x001DEED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210942, XrefRangeEnd = 210963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Protected_Virtual_New_Void_PointerEventData_Camera_4(PointerEventData param_1, Camera param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_4), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005895 RID: 22677 RVA: 0x001E0D54 File Offset: 0x001DEF54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210963, XrefRangeEnd = 210969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005896 RID: 22678 RVA: 0x001E0D98 File Offset: 0x001DEF98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210969, XrefRangeEnd = 210975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Protected_Virtual_New_Void_Single_Boolean_3(float param_1, bool param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_3), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005897 RID: 22679 RVA: 0x001E0E0C File Offset: 0x001DF00C
		[CallerCount(0)]
		public unsafe Vector2 Method_Public_Vector2_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Vector2_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005898 RID: 22680 RVA: 0x001E0E5C File Offset: 0x001DF05C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 210997, RefRangeEnd = 211005, XrefRangeStart = 210975, XrefRangeEnd = 210997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005899 RID: 22681 RVA: 0x001E0EA0 File Offset: 0x001DF0A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211005, XrefRangeEnd = 211011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Protected_Virtual_New_Void_Single_Boolean_4(float param_1, bool param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_4), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600589A RID: 22682 RVA: 0x001E0F14 File Offset: 0x001DF114
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 210705, RefRangeEnd = 210709, XrefRangeStart = 210705, XrefRangeEnd = 210709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_4(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600589B RID: 22683 RVA: 0x001E0F68 File Offset: 0x001DF168
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 210705, RefRangeEnd = 210709, XrefRangeStart = 210705, XrefRangeEnd = 210709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_5(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600589C RID: 22684 RVA: 0x001E0FBC File Offset: 0x001DF1BC
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600589D RID: 22685 RVA: 0x001E100C File Offset: 0x001DF20C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Slider2DEvent_0(Slider2D.Slider2DEvent param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Slider2DEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600589E RID: 22686 RVA: 0x001E1068 File Offset: 0x001DF268
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Single_2(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x060058B6 RID: 22710 RVA: 0x001E18BC File Offset: 0x001DFABC
		// (set) Token: 0x060058A0 RID: 22688 RVA: 0x001E1110 File Offset: 0x001DF310
		public unsafe bool prop_Boolean_1
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_get_InverseX_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211015, XrefRangeEnd = 211019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_set_InverseX_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060058A2 RID: 22690 RVA: 0x001E11BC File Offset: 0x001DF3BC
		[CallerCount(0)]
		public unsafe Slider2D.Slider2DEvent Method_Public_Slider2DEvent_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Slider2DEvent_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Slider2D.Slider2DEvent>(intPtr3) : null;
		}

		// Token: 0x060058A3 RID: 22691 RVA: 0x001E1214 File Offset: 0x001DF414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211019, XrefRangeEnd = 211020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Public_Single_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Single_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060058A4 RID: 22692 RVA: 0x001E1264 File Offset: 0x001DF464
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 210800, RefRangeEnd = 210805, XrefRangeStart = 210800, XrefRangeEnd = 210805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_6(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060058A5 RID: 22693 RVA: 0x001E12B8 File Offset: 0x001DF4B8
		[CallerCount(0)]
		public unsafe virtual void Method_Public_Virtual_New_Void_Single_0(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060058A6 RID: 22694 RVA: 0x001E1318 File Offset: 0x001DF518
		[CallerCount(0)]
		public unsafe bool Method_Private_Boolean_PointerEventData_PDM_4(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060058A7 RID: 22695 RVA: 0x001E1380 File Offset: 0x001DF580
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211020, XrefRangeEnd = 211024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_10(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060058A8 RID: 22696 RVA: 0x001E13D4 File Offset: 0x001DF5D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 211030, RefRangeEnd = 211032, XrefRangeStart = 211024, XrefRangeEnd = 211030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060058A9 RID: 22697 RVA: 0x001E1418 File Offset: 0x001DF618
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060058AA RID: 22698 RVA: 0x001E1468 File Offset: 0x001DF668
		[CallerCount(0)]
		public unsafe virtual void Method_Public_Virtual_New_Void_Single_1(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_Single_1), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060058AB RID: 22699 RVA: 0x001E14C8 File Offset: 0x001DF6C8
		[CallerCount(0)]
		public unsafe bool Method_Private_Boolean_PointerEventData_0(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060058AC RID: 22700 RVA: 0x001E1530 File Offset: 0x001DF730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211032, XrefRangeEnd = 211035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060058AD RID: 22701 RVA: 0x001E1580 File Offset: 0x001DF780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211035, XrefRangeEnd = 211039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Vector2_PDM_4(Vector2 param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060058AE RID: 22702 RVA: 0x001E15D4 File Offset: 0x001DF7D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211039, XrefRangeEnd = 211055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnPointerDown(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_OnPointerDown_Public_Virtual_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060058AF RID: 22703 RVA: 0x001E1638 File Offset: 0x001DF838
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Transform Method_Private_Virtual_Final_New_Transform_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_Transform_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x060058B2 RID: 22706 RVA: 0x001E173C File Offset: 0x001DF93C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211059, XrefRangeEnd = 211060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_New_Void_PointerEventData_2(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_2), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060058B3 RID: 22707 RVA: 0x001E17A0 File Offset: 0x001DF9A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211060, XrefRangeEnd = 211066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Protected_Virtual_New_Void_Single_Boolean_5(float param_1, bool param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_5), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060058B4 RID: 22708 RVA: 0x001E1814 File Offset: 0x001DFA14
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Single_PDM_3(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060058B5 RID: 22709 RVA: 0x001E1868 File Offset: 0x001DFA68
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Single_3(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060058B7 RID: 22711 RVA: 0x001E190C File Offset: 0x001DFB0C
		[CallerCount(0)]
		public unsafe RectTransform Method_Public_RectTransform_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_RectTransform_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x060058B8 RID: 22712 RVA: 0x001E1964 File Offset: 0x001DFB64
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060058BA RID: 22714 RVA: 0x001E1A08 File Offset: 0x001DFC08
		[CallerCount(0)]
		public unsafe Slider2D.Slider2DEvent Method_Public_Slider2DEvent_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Slider2DEvent_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Slider2D.Slider2DEvent>(intPtr3) : null;
		}

		// Token: 0x060058BB RID: 22715 RVA: 0x001E1A60 File Offset: 0x001DFC60
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_New_Void_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_2), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060058BC RID: 22716 RVA: 0x001E1AB0 File Offset: 0x001DFCB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211066, XrefRangeEnd = 211070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Boolean_PDM_11(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060058BD RID: 22717 RVA: 0x001E1B04 File Offset: 0x001DFD04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211070, XrefRangeEnd = 211076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Protected_Virtual_New_Void_Single_Boolean_6(float param_1, bool param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_6), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060058BE RID: 22718 RVA: 0x001E1B78 File Offset: 0x001DFD78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211076, XrefRangeEnd = 211077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDrag(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_OnDrag_Public_Virtual_New_Void_PointerEventData_3), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060058BF RID: 22719 RVA: 0x001E1BDC File Offset: 0x001DFDDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_PDM_3(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060058C1 RID: 22721 RVA: 0x001E1C84 File Offset: 0x001DFE84
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Single_4(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060058C2 RID: 22722 RVA: 0x001E1CD8 File Offset: 0x001DFED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211081, XrefRangeEnd = 211085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Vector2_PDM_5(Vector2 param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060058C3 RID: 22723 RVA: 0x001E1D2C File Offset: 0x001DFF2C
		[CallerCount(0)]
		public unsafe float Method_Public_Single_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Public_Single_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060058C5 RID: 22725 RVA: 0x001E1DDC File Offset: 0x001DFFDC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_New_Void_CanvasUpdate_5(CanvasUpdate param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_5), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060058C6 RID: 22726 RVA: 0x001E1E3C File Offset: 0x001E003C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 211085, XrefRangeEnd = 211099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDidApplyAnimationProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Slider2D.NativeMethodInfoPtr_OnDidApplyAnimationProperties_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060058C7 RID: 22727 RVA: 0x001E1E8C File Offset: 0x001E008C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Transform Method_Private_Virtual_Final_New_Transform_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_Transform_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
		}

		// Token: 0x060058C8 RID: 22728 RVA: 0x001E1EE4 File Offset: 0x001E00E4
		// Note: this type is marked as 'beforefieldinit'.
		static Slider2D()
		{
			Il2CppClassPointerStore<Slider2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "AdvancedColorPicker", "Slider2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Slider2D>.NativeClassPtr);
			Slider2D.NativeFieldInfoPtr_m_HandleRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, "m_HandleRect");
			Slider2D.NativeFieldInfoPtr_m_MinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, "m_MinValue");
			Slider2D.NativeFieldInfoPtr_m_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, "m_MaxValue");
			Slider2D.NativeFieldInfoPtr_m_WholeNumbers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, "m_WholeNumbers");
			Slider2D.NativeFieldInfoPtr_m_ValueX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, "m_ValueX");
			Slider2D.NativeFieldInfoPtr_m_ValueY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, "m_ValueY");
			Slider2D.NativeFieldInfoPtr_inverseX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, "inverseX");
			Slider2D.NativeFieldInfoPtr_inverseY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, "inverseY");
			Slider2D.NativeFieldInfoPtr_m_OnValueChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, "m_OnValueChanged");
			Slider2D.NativeFieldInfoPtr_field_Private_Transform_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, "APCKKBGELEM");
			Slider2D.NativeFieldInfoPtr_field_Protected_RectTransform_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, "FAKNMLAMKJI");
			Slider2D.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, "NLFPGCGFPND");
			Slider2D.NativeFieldInfoPtr_field_Private_DrivenRectTransformTracker_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, "GCPGNPCMGNP");
			Slider2D.NativeMethodInfoPtr_Method_Private_Single_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677683);
			Slider2D.NativeMethodInfoPtr_OnPointerUp_Public_Virtual_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677684);
			Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677685);
			Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677686);
			Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677687);
			Slider2D.NativeMethodInfoPtr_Method_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677688);
			Slider2D.NativeMethodInfoPtr_get_valueX_Public_Virtual_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677689);
			Slider2D.NativeMethodInfoPtr_UnityEngine_UI_ICanvasElement_get_transform_Private_Virtual_Final_New_Transform_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677690);
			Slider2D.NativeMethodInfoPtr_get_normalizedValueX_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677691);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677692);
			Slider2D.NativeMethodInfoPtr_Method_Public_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677693);
			Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677694);
			Slider2D.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677695);
			Slider2D.NativeMethodInfoPtr_get_maxValue_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677696);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677697);
			Slider2D.NativeMethodInfoPtr_OnMove_Public_Virtual_Void_AxisEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677698);
			Slider2D.NativeMethodInfoPtr_set_onValueChanged_Public_set_Void_Slider2DEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677699);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677700);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677701);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677702);
			Slider2D.NativeMethodInfoPtr_LayoutComplete_Public_Virtual_New_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677703);
			Slider2D.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677704);
			Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677705);
			Slider2D.NativeMethodInfoPtr_set_normalizedValueY_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677706);
			Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677707);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677708);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677709);
			Slider2D.NativeMethodInfoPtr_Method_Public_Single_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677710);
			Slider2D.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677711);
			Slider2D.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677712);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677713);
			Slider2D.NativeMethodInfoPtr_set_wholeNumbers_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677714);
			Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677715);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677716);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677717);
			Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677718);
			Slider2D.NativeMethodInfoPtr_Method_Public_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677719);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677720);
			Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677721);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677722);
			Slider2D.NativeMethodInfoPtr_Method_Private_Single_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677723);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677724);
			Slider2D.NativeMethodInfoPtr_OnRectTransformDimensionsChange_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677725);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677726);
			Slider2D.NativeMethodInfoPtr_Method_Public_Single_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677727);
			Slider2D.NativeMethodInfoPtr_OnInitializePotentialDrag_Public_Virtual_New_Void_PointerEventData_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677728);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677729);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Single_Single_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677730);
			Slider2D.NativeMethodInfoPtr_Method_Private_Single_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677731);
			Slider2D.NativeMethodInfoPtr_get_valueY_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677732);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677733);
			Slider2D.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677734);
			Slider2D.NativeMethodInfoPtr_GraphicUpdateComplete_Public_Virtual_New_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677735);
			Slider2D.NativeMethodInfoPtr_get_wholeNumbers_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677736);
			Slider2D.NativeMethodInfoPtr_Method_Public_Single_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677737);
			Slider2D.NativeMethodInfoPtr_Method_Public_Slider2DEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677738);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677739);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677740);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Single_Single_Int32_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677741);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677742);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677743);
			Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677744);
			Slider2D.NativeMethodInfoPtr_set_handleRect_Public_set_Void_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677745);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677746);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677747);
			Slider2D.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_Transform_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677748);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677749);
			Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677750);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677751);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677752);
			Slider2D.NativeMethodInfoPtr_Rebuild_Public_Virtual_New_Void_CanvasUpdate_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677753);
			Slider2D.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677754);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677755);
			Slider2D.NativeMethodInfoPtr_Method_Public_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677756);
			Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677757);
			Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677758);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Single_Single_Int32_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677759);
			Slider2D.NativeMethodInfoPtr_get_InverseY_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677760);
			Slider2D.NativeMethodInfoPtr_get_normalizedValueY_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677761);
			Slider2D.NativeMethodInfoPtr_Method_Public_Vector2_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677762);
			Slider2D.NativeMethodInfoPtr_set_normalizedValueX_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677763);
			Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677764);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677765);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677766);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677767);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677768);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677769);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677770);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Single_Single_Int32_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677771);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677772);
			Slider2D.NativeMethodInfoPtr_Method_Public_Vector2_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677773);
			Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677774);
			Slider2D.NativeMethodInfoPtr_Method_Public_Vector2_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677775);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677776);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677777);
			Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677778);
			Slider2D.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677779);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677780);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677781);
			Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677782);
			Slider2D.NativeMethodInfoPtr_get_minValue_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677783);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677784);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677785);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677786);
			Slider2D.NativeMethodInfoPtr_Method_Public_Vector2_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677787);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677788);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677789);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677790);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677791);
			Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677792);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Slider2DEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677793);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677794);
			Slider2D.NativeMethodInfoPtr_set_minValue_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677795);
			Slider2D.NativeMethodInfoPtr_set_InverseX_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677796);
			Slider2D.NativeMethodInfoPtr_get_handleRect_Public_get_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677797);
			Slider2D.NativeMethodInfoPtr_Method_Public_Slider2DEvent_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677798);
			Slider2D.NativeMethodInfoPtr_Method_Public_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677799);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677800);
			Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677801);
			Slider2D.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677802);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677803);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677804);
			Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677805);
			Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_Single_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677806);
			Slider2D.NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677807);
			Slider2D.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677808);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677809);
			Slider2D.NativeMethodInfoPtr_OnPointerDown_Public_Virtual_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677810);
			Slider2D.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_Transform_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677811);
			Slider2D.NativeMethodInfoPtr_get_onValueChanged_Public_get_Slider2DEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677812);
			Slider2D.NativeMethodInfoPtr_set_InverseY_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677813);
			Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677814);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677815);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677816);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677817);
			Slider2D.NativeMethodInfoPtr_get_InverseX_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677818);
			Slider2D.NativeMethodInfoPtr_Method_Public_RectTransform_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677819);
			Slider2D.NativeMethodInfoPtr_Method_Public_Boolean_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677820);
			Slider2D.NativeMethodInfoPtr_set_valueY_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677821);
			Slider2D.NativeMethodInfoPtr_Method_Public_Slider2DEvent_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677822);
			Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677823);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677824);
			Slider2D.NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677825);
			Slider2D.NativeMethodInfoPtr_OnDrag_Public_Virtual_New_Void_PointerEventData_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677826);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677827);
			Slider2D.NativeMethodInfoPtr_set_maxValue_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677828);
			Slider2D.NativeMethodInfoPtr_Method_Private_Void_Single_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677829);
			Slider2D.NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677830);
			Slider2D.NativeMethodInfoPtr_Method_Public_Single_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677831);
			Slider2D.NativeMethodInfoPtr_set_valueX_Public_Virtual_New_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677832);
			Slider2D.NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677833);
			Slider2D.NativeMethodInfoPtr_OnDidApplyAnimationProperties_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677834);
			Slider2D.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_Transform_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, 100677835);
		}

		// Token: 0x060058C9 RID: 22729 RVA: 0x000C8DE0 File Offset: 0x000C6FE0
		public Slider2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x060058CA RID: 22730 RVA: 0x001E2C0C File Offset: 0x001E0E0C
		// (set) Token: 0x060058CB RID: 22731 RVA: 0x001E2C40 File Offset: 0x001E0E40
		public unsafe RectTransform m_HandleRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_m_HandleRect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_m_HandleRect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x060058CC RID: 22732 RVA: 0x001E2C68 File Offset: 0x001E0E68
		// (set) Token: 0x060058CD RID: 22733 RVA: 0x001E2C90 File Offset: 0x001E0E90
		public unsafe Vector2 m_MinValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_m_MinValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_m_MinValue)) = value;
			}
		}

		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x060058CE RID: 22734 RVA: 0x001E2CB4 File Offset: 0x001E0EB4
		// (set) Token: 0x060058CF RID: 22735 RVA: 0x001E2CDC File Offset: 0x001E0EDC
		public unsafe Vector2 m_MaxValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_m_MaxValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_m_MaxValue)) = value;
			}
		}

		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x060058D0 RID: 22736 RVA: 0x001E2D00 File Offset: 0x001E0F00
		// (set) Token: 0x060058D1 RID: 22737 RVA: 0x001E2D28 File Offset: 0x001E0F28
		public unsafe bool m_WholeNumbers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_m_WholeNumbers);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_m_WholeNumbers)) = value;
			}
		}

		// Token: 0x1700109D RID: 4253
		// (get) Token: 0x060058D2 RID: 22738 RVA: 0x001E2D4C File Offset: 0x001E0F4C
		// (set) Token: 0x060058D3 RID: 22739 RVA: 0x001E2D74 File Offset: 0x001E0F74
		public unsafe float m_ValueX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_m_ValueX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_m_ValueX)) = value;
			}
		}

		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x060058D4 RID: 22740 RVA: 0x001E2D98 File Offset: 0x001E0F98
		// (set) Token: 0x060058D5 RID: 22741 RVA: 0x001E2DC0 File Offset: 0x001E0FC0
		public unsafe float m_ValueY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_m_ValueY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_m_ValueY)) = value;
			}
		}

		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x060058D6 RID: 22742 RVA: 0x001E2DE4 File Offset: 0x001E0FE4
		// (set) Token: 0x060058D7 RID: 22743 RVA: 0x001E2E0C File Offset: 0x001E100C
		public unsafe bool inverseX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_inverseX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_inverseX)) = value;
			}
		}

		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x060058D8 RID: 22744 RVA: 0x001E2E30 File Offset: 0x001E1030
		// (set) Token: 0x060058D9 RID: 22745 RVA: 0x001E2E58 File Offset: 0x001E1058
		public unsafe bool inverseY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_inverseY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_inverseY)) = value;
			}
		}

		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x060058DA RID: 22746 RVA: 0x001E2E7C File Offset: 0x001E107C
		// (set) Token: 0x060058DB RID: 22747 RVA: 0x001E2EB0 File Offset: 0x001E10B0
		public unsafe Slider2D.Slider2DEvent m_OnValueChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_m_OnValueChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Slider2D.Slider2DEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_m_OnValueChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x060058DC RID: 22748 RVA: 0x001E2ED8 File Offset: 0x001E10D8
		// (set) Token: 0x060058DD RID: 22749 RVA: 0x001E2F0C File Offset: 0x001E110C
		public unsafe Transform field_Private_Transform_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_field_Private_Transform_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_field_Private_Transform_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x060058DE RID: 22750 RVA: 0x001E2F34 File Offset: 0x001E1134
		// (set) Token: 0x060058DF RID: 22751 RVA: 0x001E2F68 File Offset: 0x001E1168
		public unsafe RectTransform field_Protected_RectTransform_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_field_Protected_RectTransform_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_field_Protected_RectTransform_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x060058E0 RID: 22752 RVA: 0x001E2F90 File Offset: 0x001E1190
		// (set) Token: 0x060058E1 RID: 22753 RVA: 0x001E2FB8 File Offset: 0x001E11B8
		public unsafe Vector2 field_Private_Vector2_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_field_Private_Vector2_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
			}
		}

		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x060058E2 RID: 22754 RVA: 0x001E2FDC File Offset: 0x001E11DC
		// (set) Token: 0x060058E3 RID: 22755 RVA: 0x001E3004 File Offset: 0x001E1204
		public unsafe DrivenRectTransformTracker field_Private_DrivenRectTransformTracker_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_field_Private_DrivenRectTransformTracker_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Slider2D.NativeFieldInfoPtr_field_Private_DrivenRectTransformTracker_0)) = value;
			}
		}

		// Token: 0x04004898 RID: 18584
		private static readonly IntPtr NativeFieldInfoPtr_m_HandleRect;

		// Token: 0x04004899 RID: 18585
		private static readonly IntPtr NativeFieldInfoPtr_m_MinValue;

		// Token: 0x0400489A RID: 18586
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxValue;

		// Token: 0x0400489B RID: 18587
		private static readonly IntPtr NativeFieldInfoPtr_m_WholeNumbers;

		// Token: 0x0400489C RID: 18588
		private static readonly IntPtr NativeFieldInfoPtr_m_ValueX;

		// Token: 0x0400489D RID: 18589
		private static readonly IntPtr NativeFieldInfoPtr_m_ValueY;

		// Token: 0x0400489E RID: 18590
		private static readonly IntPtr NativeFieldInfoPtr_inverseX;

		// Token: 0x0400489F RID: 18591
		private static readonly IntPtr NativeFieldInfoPtr_inverseY;

		// Token: 0x040048A0 RID: 18592
		private static readonly IntPtr NativeFieldInfoPtr_m_OnValueChanged;

		// Token: 0x040048A1 RID: 18593
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Transform_0;

		// Token: 0x040048A2 RID: 18594
		private static readonly IntPtr NativeFieldInfoPtr_field_Protected_RectTransform_0;

		// Token: 0x040048A3 RID: 18595
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

		// Token: 0x040048A4 RID: 18596
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DrivenRectTransformTracker_0;

		// Token: 0x040048A5 RID: 18597
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Single_Int32_PDM_0;

		// Token: 0x040048A6 RID: 18598
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerUp_Public_Virtual_Void_PointerEventData_0;

		// Token: 0x040048A7 RID: 18599
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_0;

		// Token: 0x040048A8 RID: 18600
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_0;

		// Token: 0x040048A9 RID: 18601
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_1;

		// Token: 0x040048AA RID: 18602
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_0;

		// Token: 0x040048AB RID: 18603
		private static readonly IntPtr NativeMethodInfoPtr_get_valueX_Public_Virtual_New_get_Single_0;

		// Token: 0x040048AC RID: 18604
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UI_ICanvasElement_get_transform_Private_Virtual_Final_New_Transform_4;

		// Token: 0x040048AD RID: 18605
		private static readonly IntPtr NativeMethodInfoPtr_get_normalizedValueX_Public_get_Single_0;

		// Token: 0x040048AE RID: 18606
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_0;

		// Token: 0x040048AF RID: 18607
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Vector2_0;

		// Token: 0x040048B0 RID: 18608
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_0;

		// Token: 0x040048B1 RID: 18609
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_0;

		// Token: 0x040048B2 RID: 18610
		private static readonly IntPtr NativeMethodInfoPtr_get_maxValue_Public_get_Vector2_0;

		// Token: 0x040048B3 RID: 18611
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_0;

		// Token: 0x040048B4 RID: 18612
		private static readonly IntPtr NativeMethodInfoPtr_OnMove_Public_Virtual_Void_AxisEventData_0;

		// Token: 0x040048B5 RID: 18613
		private static readonly IntPtr NativeMethodInfoPtr_set_onValueChanged_Public_set_Void_Slider2DEvent_0;

		// Token: 0x040048B6 RID: 18614
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_0;

		// Token: 0x040048B7 RID: 18615
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_0;

		// Token: 0x040048B8 RID: 18616
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_1;

		// Token: 0x040048B9 RID: 18617
		private static readonly IntPtr NativeMethodInfoPtr_LayoutComplete_Public_Virtual_New_Void_3;

		// Token: 0x040048BA RID: 18618
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040048BB RID: 18619
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_2;

		// Token: 0x040048BC RID: 18620
		private static readonly IntPtr NativeMethodInfoPtr_set_normalizedValueY_Public_set_Void_Single_0;

		// Token: 0x040048BD RID: 18621
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_1;

		// Token: 0x040048BE RID: 18622
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_0;

		// Token: 0x040048BF RID: 18623
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_0;

		// Token: 0x040048C0 RID: 18624
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_1;

		// Token: 0x040048C1 RID: 18625
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_Transform_0;

		// Token: 0x040048C2 RID: 18626
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0;

		// Token: 0x040048C3 RID: 18627
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_PDM_0;

		// Token: 0x040048C4 RID: 18628
		private static readonly IntPtr NativeMethodInfoPtr_set_wholeNumbers_Public_set_Void_Boolean_0;

		// Token: 0x040048C5 RID: 18629
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_3;

		// Token: 0x040048C6 RID: 18630
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_0;

		// Token: 0x040048C7 RID: 18631
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0;

		// Token: 0x040048C8 RID: 18632
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_2;

		// Token: 0x040048C9 RID: 18633
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_RectTransform_0;

		// Token: 0x040048CA RID: 18634
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_1;

		// Token: 0x040048CB RID: 18635
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_4;

		// Token: 0x040048CC RID: 18636
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_2;

		// Token: 0x040048CD RID: 18637
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Single_Int32_PDM_1;

		// Token: 0x040048CE RID: 18638
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_1;

		// Token: 0x040048CF RID: 18639
		private static readonly IntPtr NativeMethodInfoPtr_OnRectTransformDimensionsChange_Protected_Virtual_Void_0;

		// Token: 0x040048D0 RID: 18640
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_1;

		// Token: 0x040048D1 RID: 18641
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_2;

		// Token: 0x040048D2 RID: 18642
		private static readonly IntPtr NativeMethodInfoPtr_OnInitializePotentialDrag_Public_Virtual_New_Void_PointerEventData_3;

		// Token: 0x040048D3 RID: 18643
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_3;

		// Token: 0x040048D4 RID: 18644
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Single_Single_Int32_PDM_0;

		// Token: 0x040048D5 RID: 18645
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Single_Int32_PDM_2;

		// Token: 0x040048D6 RID: 18646
		private static readonly IntPtr NativeMethodInfoPtr_get_valueY_Public_get_Single_0;

		// Token: 0x040048D7 RID: 18647
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

		// Token: 0x040048D8 RID: 18648
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_1;

		// Token: 0x040048D9 RID: 18649
		private static readonly IntPtr NativeMethodInfoPtr_GraphicUpdateComplete_Public_Virtual_New_Void_3;

		// Token: 0x040048DA RID: 18650
		private static readonly IntPtr NativeMethodInfoPtr_get_wholeNumbers_Public_get_Boolean_0;

		// Token: 0x040048DB RID: 18651
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_3;

		// Token: 0x040048DC RID: 18652
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Slider2DEvent_0;

		// Token: 0x040048DD RID: 18653
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_PDM_1;

		// Token: 0x040048DE RID: 18654
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_4;

		// Token: 0x040048DF RID: 18655
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Single_Single_Int32_PDM_1;

		// Token: 0x040048E0 RID: 18656
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_1;

		// Token: 0x040048E1 RID: 18657
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_2;

		// Token: 0x040048E2 RID: 18658
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_1;

		// Token: 0x040048E3 RID: 18659
		private static readonly IntPtr NativeMethodInfoPtr_set_handleRect_Public_set_Void_RectTransform_0;

		// Token: 0x040048E4 RID: 18660
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_1;

		// Token: 0x040048E5 RID: 18661
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_1;

		// Token: 0x040048E6 RID: 18662
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_Transform_1;

		// Token: 0x040048E7 RID: 18663
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

		// Token: 0x040048E8 RID: 18664
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_5;

		// Token: 0x040048E9 RID: 18665
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_5;

		// Token: 0x040048EA RID: 18666
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_2;

		// Token: 0x040048EB RID: 18667
		private static readonly IntPtr NativeMethodInfoPtr_Rebuild_Public_Virtual_New_Void_CanvasUpdate_6;

		// Token: 0x040048EC RID: 18668
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_2;

		// Token: 0x040048ED RID: 18669
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_6;

		// Token: 0x040048EE RID: 18670
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_0;

		// Token: 0x040048EF RID: 18671
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_0;

		// Token: 0x040048F0 RID: 18672
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_6;

		// Token: 0x040048F1 RID: 18673
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Single_Single_Int32_PDM_2;

		// Token: 0x040048F2 RID: 18674
		private static readonly IntPtr NativeMethodInfoPtr_get_InverseY_Public_get_Boolean_0;

		// Token: 0x040048F3 RID: 18675
		private static readonly IntPtr NativeMethodInfoPtr_get_normalizedValueY_Public_get_Single_0;

		// Token: 0x040048F4 RID: 18676
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Vector2_1;

		// Token: 0x040048F5 RID: 18677
		private static readonly IntPtr NativeMethodInfoPtr_set_normalizedValueX_Public_set_Void_Single_0;

		// Token: 0x040048F6 RID: 18678
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Single_0;

		// Token: 0x040048F7 RID: 18679
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_1;

		// Token: 0x040048F8 RID: 18680
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_2;

		// Token: 0x040048F9 RID: 18681
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_7;

		// Token: 0x040048FA RID: 18682
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_2;

		// Token: 0x040048FB RID: 18683
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_8;

		// Token: 0x040048FC RID: 18684
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_PDM_2;

		// Token: 0x040048FD RID: 18685
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Single_Single_Int32_PDM_3;

		// Token: 0x040048FE RID: 18686
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_9;

		// Token: 0x040048FF RID: 18687
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Vector2_2;

		// Token: 0x04004900 RID: 18688
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_3;

		// Token: 0x04004901 RID: 18689
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Vector2_3;

		// Token: 0x04004902 RID: 18690
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_2;

		// Token: 0x04004903 RID: 18691
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_3;

		// Token: 0x04004904 RID: 18692
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_1;

		// Token: 0x04004905 RID: 18693
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_3;

		// Token: 0x04004906 RID: 18694
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_3;

		// Token: 0x04004907 RID: 18695
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_3;

		// Token: 0x04004908 RID: 18696
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_4;

		// Token: 0x04004909 RID: 18697
		private static readonly IntPtr NativeMethodInfoPtr_get_minValue_Public_get_Vector2_0;

		// Token: 0x0400490A RID: 18698
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_PointerEventData_Camera_4;

		// Token: 0x0400490B RID: 18699
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

		// Token: 0x0400490C RID: 18700
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_3;

		// Token: 0x0400490D RID: 18701
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Vector2_4;

		// Token: 0x0400490E RID: 18702
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_2;

		// Token: 0x0400490F RID: 18703
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_4;

		// Token: 0x04004910 RID: 18704
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_4;

		// Token: 0x04004911 RID: 18705
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_5;

		// Token: 0x04004912 RID: 18706
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_7;

		// Token: 0x04004913 RID: 18707
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Slider2DEvent_0;

		// Token: 0x04004914 RID: 18708
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_2;

		// Token: 0x04004915 RID: 18709
		private static readonly IntPtr NativeMethodInfoPtr_set_minValue_Public_set_Void_Vector2_0;

		// Token: 0x04004916 RID: 18710
		private static readonly IntPtr NativeMethodInfoPtr_set_InverseX_Public_set_Void_Boolean_0;

		// Token: 0x04004917 RID: 18711
		private static readonly IntPtr NativeMethodInfoPtr_get_handleRect_Public_get_RectTransform_0;

		// Token: 0x04004918 RID: 18712
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Slider2DEvent_1;

		// Token: 0x04004919 RID: 18713
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_PDM_1;

		// Token: 0x0400491A RID: 18714
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_6;

		// Token: 0x0400491B RID: 18715
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_Single_0;

		// Token: 0x0400491C RID: 18716
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_PDM_4;

		// Token: 0x0400491D RID: 18717
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_10;

		// Token: 0x0400491E RID: 18718
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_3;

		// Token: 0x0400491F RID: 18719
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_8;

		// Token: 0x04004920 RID: 18720
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_Single_1;

		// Token: 0x04004921 RID: 18721
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Boolean_PointerEventData_0;

		// Token: 0x04004922 RID: 18722
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x04004923 RID: 18723
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_4;

		// Token: 0x04004924 RID: 18724
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerDown_Public_Virtual_Void_PointerEventData_0;

		// Token: 0x04004925 RID: 18725
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_Transform_2;

		// Token: 0x04004926 RID: 18726
		private static readonly IntPtr NativeMethodInfoPtr_get_onValueChanged_Public_get_Slider2DEvent_0;

		// Token: 0x04004927 RID: 18727
		private static readonly IntPtr NativeMethodInfoPtr_set_InverseY_Public_set_Void_Boolean_0;

		// Token: 0x04004928 RID: 18728
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_PointerEventData_2;

		// Token: 0x04004929 RID: 18729
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_5;

		// Token: 0x0400492A RID: 18730
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_PDM_3;

		// Token: 0x0400492B RID: 18731
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_3;

		// Token: 0x0400492C RID: 18732
		private static readonly IntPtr NativeMethodInfoPtr_get_InverseX_Public_get_Boolean_0;

		// Token: 0x0400492D RID: 18733
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_RectTransform_1;

		// Token: 0x0400492E RID: 18734
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_9;

		// Token: 0x0400492F RID: 18735
		private static readonly IntPtr NativeMethodInfoPtr_set_valueY_Public_set_Void_Single_0;

		// Token: 0x04004930 RID: 18736
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Slider2DEvent_2;

		// Token: 0x04004931 RID: 18737
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_2;

		// Token: 0x04004932 RID: 18738
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Boolean_PDM_11;

		// Token: 0x04004933 RID: 18739
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Virtual_New_Void_Single_Boolean_6;

		// Token: 0x04004934 RID: 18740
		private static readonly IntPtr NativeMethodInfoPtr_OnDrag_Public_Virtual_New_Void_PointerEventData_3;

		// Token: 0x04004935 RID: 18741
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_3;

		// Token: 0x04004936 RID: 18742
		private static readonly IntPtr NativeMethodInfoPtr_set_maxValue_Public_set_Void_Vector2_0;

		// Token: 0x04004937 RID: 18743
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_4;

		// Token: 0x04004938 RID: 18744
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Vector2_PDM_5;

		// Token: 0x04004939 RID: 18745
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Single_4;

		// Token: 0x0400493A RID: 18746
		private static readonly IntPtr NativeMethodInfoPtr_set_valueX_Public_Virtual_New_set_Void_Single_0;

		// Token: 0x0400493B RID: 18747
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_New_Void_CanvasUpdate_5;

		// Token: 0x0400493C RID: 18748
		private static readonly IntPtr NativeMethodInfoPtr_OnDidApplyAnimationProperties_Protected_Virtual_Void_0;

		// Token: 0x0400493D RID: 18749
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_Transform_3;

		// Token: 0x020001EE RID: 494
		[Serializable]
		public class Slider2DEvent : UnityEvent<float, float>
		{
			// Token: 0x060058E4 RID: 22756 RVA: 0x001E3028 File Offset: 0x001E1228
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 210601, XrefRangeEnd = 210604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Slider2DEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Slider2D.Slider2DEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Slider2D.Slider2DEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060058E5 RID: 22757 RVA: 0x001E3073 File Offset: 0x001E1273
			// Note: this type is marked as 'beforefieldinit'.
			static Slider2DEvent()
			{
				Il2CppClassPointerStore<Slider2D.Slider2DEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Slider2D>.NativeClassPtr, "Slider2DEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Slider2D.Slider2DEvent>.NativeClassPtr);
				Slider2D.Slider2DEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Slider2D.Slider2DEvent>.NativeClassPtr, 100677836);
			}

			// Token: 0x060058E6 RID: 22758 RVA: 0x000C9157 File Offset: 0x000C7357
			public Slider2DEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400493E RID: 18750
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
