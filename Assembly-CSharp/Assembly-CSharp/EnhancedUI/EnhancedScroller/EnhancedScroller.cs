using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EnhancedUI.EnhancedScroller
{
	// Token: 0x02000105 RID: 261
	public class EnhancedScroller : MonoBehaviour
	{
		// Token: 0x06002FA2 RID: 12194 RVA: 0x001001B0 File Offset: 0x000FE3B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123150, XrefRangeEnd = 123151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCellViewIndexAtPosition(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_GetCellViewIndexAtPosition_Public_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FA3 RID: 12195 RVA: 0x00100214 File Offset: 0x000FE414
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 123172, RefRangeEnd = 123173, XrefRangeStart = 123151, XrefRangeEnd = 123172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FA4 RID: 12196 RVA: 0x00100258 File Offset: 0x000FE458
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Boolean_PDM_0(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06002FCB RID: 12235 RVA: 0x001011C0 File Offset: 0x000FF3C0
		// (set) Token: 0x06002FA5 RID: 12197 RVA: 0x001002AC File Offset: 0x000FE4AC
		public unsafe bool prop_Boolean_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_Loop_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123173, XrefRangeEnd = 123177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_set_Loop_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002FA6 RID: 12198 RVA: 0x00100300 File Offset: 0x000FE500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123177, XrefRangeEnd = 123183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetScrollPositionForDataIndex(int param_1, EnhancedScroller.EnumNPublicSealedvaBeAf3vUnique param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_GetScrollPositionForDataIndex_Public_Single_Int32_EnumNPublicSealedvaBeAf3vUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06002FA7 RID: 12199 RVA: 0x00100378 File Offset: 0x000FE578
		public unsafe ScrollRect prop_ScrollRect_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_ScrollRect_Public_get_ScrollRect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScrollRect>(intPtr3) : null;
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06002FCD RID: 12237 RVA: 0x00101278 File Offset: 0x000FF478
		// (set) Token: 0x06002FA8 RID: 12200 RVA: 0x001003D0 File Offset: 0x000FE5D0
		public unsafe float prop_Single_1
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_lookAheadAfter_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_set_lookAheadAfter_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002FA9 RID: 12201 RVA: 0x00100424 File Offset: 0x000FE624
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 123189, RefRangeEnd = 123194, XrefRangeStart = 123183, XrefRangeEnd = 123189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnhancedScrollerCellView GetCellViewAtDataIndex(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_GetCellViewAtDataIndex_Public_EnhancedScrollerCellView_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EnhancedScrollerCellView>(intPtr3) : null;
			}
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06002FAA RID: 12202 RVA: 0x0010048C File Offset: 0x000FE68C
		public unsafe int prop_Int32_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_StartCellViewIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FAB RID: 12203 RVA: 0x001004DC File Offset: 0x000FE6DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123194, XrefRangeEnd = 123195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_0(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FAC RID: 12204 RVA: 0x00100558 File Offset: 0x000FE758
		[CallerCount(0)]
		public unsafe int Method_Public_Int32_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x001005A8 File Offset: 0x000FE7A8
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 123195, RefRangeEnd = 123209, XrefRangeStart = 123195, XrefRangeEnd = 123195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_0(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FAE RID: 12206 RVA: 0x00100624 File Offset: 0x000FE824
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123209, XrefRangeEnd = 123215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_EnumNPublicSealedvaimlispea34eaeaeaeaUnique_Single_Single_Single_Action_PDM_0(EnhancedScroller.EnumNPublicSealedvaimlispea34eaeaeaeaUnique param_1, float param_2, float param_3, float param_4, Action param_5)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_IEnumerator_EnumNPublicSealedvaimlispea34eaeaeaeaUnique_Single_Single_Single_Action_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06002FAF RID: 12207 RVA: 0x001006E0 File Offset: 0x000FE8E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123215, XrefRangeEnd = 123225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_OnDisable_Private_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FB0 RID: 12208 RVA: 0x00100724 File Offset: 0x000FE924
		[CallerCount(0)]
		public unsafe virtual void OnEndDrag(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_OnEndDrag_Public_Virtual_Final_New_Void_PointerEventData_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x06002FB1 RID: 12209 RVA: 0x00100780 File Offset: 0x000FE980
		// (set) Token: 0x0600301A RID: 12314 RVA: 0x00103058 File Offset: 0x00101258
		public unsafe float prop_Single_2
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_ScrollPosition_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 124193, RefRangeEnd = 124199, XrefRangeStart = 124189, XrefRangeEnd = 124193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_set_ScrollPosition_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002FB2 RID: 12210 RVA: 0x001007D0 File Offset: 0x000FE9D0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 123275, RefRangeEnd = 123280, XrefRangeStart = 123225, XrefRangeEnd = 123275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Boolean_0(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FB3 RID: 12211 RVA: 0x00100824 File Offset: 0x000FEA24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123280, XrefRangeEnd = 123281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_1(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_1, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FB4 RID: 12212 RVA: 0x001008A0 File Offset: 0x000FEAA0
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_2(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_2, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06002FB5 RID: 12213 RVA: 0x0010091C File Offset: 0x000FEB1C
		public unsafe float prop_Single_6
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 123283, RefRangeEnd = 123295, XrefRangeStart = 123281, XrefRangeEnd = 123283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_ScrollRectSize_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x0010096C File Offset: 0x000FEB6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123295, XrefRangeEnd = 123299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_Single_PDM_0(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x001009C0 File Offset: 0x000FEBC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123299, XrefRangeEnd = 123305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Method_Private_IEnumerator_EnumNPublicSealedvaimlispea34eaeaeaeaUnique_Single_Single_Single_Action_PDM_1(EnhancedScroller.EnumNPublicSealedvaimlispea34eaeaeaeaUnique param_1, float param_2, float param_3, float param_4, Action param_5)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_5);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_IEnumerator_EnumNPublicSealedvaimlispea34eaeaeaeaUnique_Single_Single_Single_Action_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06002FB8 RID: 12216 RVA: 0x00100A7C File Offset: 0x000FEC7C
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_3(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_3, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FB9 RID: 12217 RVA: 0x00100AF8 File Offset: 0x000FECF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123305, XrefRangeEnd = 123315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FBA RID: 12218 RVA: 0x00100B3C File Offset: 0x000FED3C
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_4(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_4, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FBB RID: 12219 RVA: 0x00100BB8 File Offset: 0x000FEDB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123315, XrefRangeEnd = 123316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_5(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_5, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FBC RID: 12220 RVA: 0x00100C34 File Offset: 0x000FEE34
		[CallerCount(0)]
		public unsafe void IgnoreLoopJump(bool param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_IgnoreLoopJump_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FBD RID: 12221 RVA: 0x00100C88 File Offset: 0x000FEE88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123316, XrefRangeEnd = 123326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x00100CCC File Offset: 0x000FEECC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 123330, RefRangeEnd = 123333, XrefRangeStart = 123326, XrefRangeEnd = 123330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FBF RID: 12223 RVA: 0x00100D10 File Offset: 0x000FEF10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 123341, RefRangeEnd = 123343, XrefRangeStart = 123333, XrefRangeEnd = 123341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_EnhancedScrollerCellView_0(EnhancedScrollerCellView param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_EnhancedScrollerCellView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FC0 RID: 12224 RVA: 0x00100D6C File Offset: 0x000FEF6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123343, XrefRangeEnd = 123345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_6(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_6, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x00100DE8 File Offset: 0x000FEFE8
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_7(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_7, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FC2 RID: 12226 RVA: 0x00100E64 File Offset: 0x000FF064
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 123353, RefRangeEnd = 123354, XrefRangeStart = 123345, XrefRangeEnd = 123353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Method_Private_Int32_Single_Int32_Int32_PDM_0(float param_1, int param_2, int param_3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Int32_Single_Int32_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x00100EEC File Offset: 0x000FF0EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123354, XrefRangeEnd = 123360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x00100F30 File Offset: 0x000FF130
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 123378, RefRangeEnd = 123379, XrefRangeStart = 123360, XrefRangeEnd = 123378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Private_Single_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x00100F80 File Offset: 0x000FF180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123379, XrefRangeEnd = 123392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearRecycled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_ClearRecycled_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06002FC6 RID: 12230 RVA: 0x00100FC4 File Offset: 0x000FF1C4
		public unsafe LayoutElement prop_LayoutElement_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_FirstPadder_Public_get_LayoutElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LayoutElement>(intPtr3) : null;
			}
		}

		// Token: 0x06002FC7 RID: 12231 RVA: 0x0010101C File Offset: 0x000FF21C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123392, XrefRangeEnd = 123394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetScrollPositionImmediately(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_SetScrollPositionImmediately_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FC8 RID: 12232 RVA: 0x00101070 File Offset: 0x000FF270
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_8(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_8, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FC9 RID: 12233 RVA: 0x001010EC File Offset: 0x000FF2EC
		[CallerCount(0)]
		public unsafe RectTransform Method_Public_RectTransform_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Public_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x00101144 File Offset: 0x000FF344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123394, XrefRangeEnd = 123399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_9(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_9, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FCC RID: 12236 RVA: 0x00101210 File Offset: 0x000FF410
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 123406, RefRangeEnd = 123408, XrefRangeStart = 123399, XrefRangeEnd = 123406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Int32_Int32_0(int param_1, int param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FCE RID: 12238 RVA: 0x001012C8 File Offset: 0x000FF4C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123408, XrefRangeEnd = 123411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_10(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_10, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FCF RID: 12239 RVA: 0x00101344 File Offset: 0x000FF544
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123411, XrefRangeEnd = 123424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Public_Void_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x0600302C RID: 12332 RVA: 0x00103754 File Offset: 0x00101954
		// (set) Token: 0x06002FD0 RID: 12240 RVA: 0x00101388 File Offset: 0x000FF588
		public unsafe bool prop_Boolean_2
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_IsTweening_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_set_Void_Boolean_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06002FD1 RID: 12241 RVA: 0x001013DC File Offset: 0x000FF5DC
		// (set) Token: 0x06002FD2 RID: 12242 RVA: 0x0010142C File Offset: 0x000FF62C
		public unsafe float prop_Single_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_lookAheadBefore_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_set_lookAheadBefore_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002FD3 RID: 12243 RVA: 0x00101480 File Offset: 0x000FF680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123424, XrefRangeEnd = 123573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Awake_Private_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06002FD4 RID: 12244 RVA: 0x001014C4 File Offset: 0x000FF6C4
		// (set) Token: 0x06003025 RID: 12325 RVA: 0x001034A4 File Offset: 0x001016A4
		public unsafe InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique prop_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_Delegate_Public_get_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique>(intPtr3) : null;
			}
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 123905, RefRangeEnd = 123920, XrefRangeStart = 123905, XrefRangeEnd = 123920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_set_Delegate_Public_set_Void_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002FD5 RID: 12245 RVA: 0x0010151C File Offset: 0x000FF71C
		[CallerCount(0)]
		public unsafe LayoutElement Method_Public_LayoutElement_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Public_LayoutElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LayoutElement>(intPtr3) : null;
		}

		// Token: 0x06002FD6 RID: 12246 RVA: 0x00101574 File Offset: 0x000FF774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123573, XrefRangeEnd = 123581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnhancedScrollerCellView Method_Private_EnhancedScrollerCellView_EnhancedScrollerCellView_PDM_0(EnhancedScrollerCellView param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_EnhancedScrollerCellView_EnhancedScrollerCellView_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EnhancedScrollerCellView>(intPtr3) : null;
			}
		}

		// Token: 0x06002FD7 RID: 12247 RVA: 0x001015E4 File Offset: 0x000FF7E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123581, XrefRangeEnd = 123584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_11(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_11, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FD8 RID: 12248 RVA: 0x00101660 File Offset: 0x000FF860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123584, XrefRangeEnd = 123596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Vector2_PDM_0(Vector2 param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_Vector2_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FD9 RID: 12249 RVA: 0x001016B4 File Offset: 0x000FF8B4
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_12(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_12, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FDA RID: 12250 RVA: 0x00101730 File Offset: 0x000FF930
		[CallerCount(0)]
		public unsafe virtual void OnBeginDrag(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_OnBeginDrag_Public_Virtual_Final_New_Void_PointerEventData_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06002FDB RID: 12251 RVA: 0x0010178C File Offset: 0x000FF98C
		public unsafe float prop_Single_4
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123596, XrefRangeEnd = 123597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_NormalizedScrollPosition_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FDC RID: 12252 RVA: 0x001017DC File Offset: 0x000FF9DC
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_13(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_13, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06002FDD RID: 12253 RVA: 0x00101858 File Offset: 0x000FFA58
		// (set) Token: 0x06002FDE RID: 12254 RVA: 0x001018A8 File Offset: 0x000FFAA8
		public unsafe bool prop_Boolean_1
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_IsScrolling_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002FDF RID: 12255 RVA: 0x001018FC File Offset: 0x000FFAFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123597, XrefRangeEnd = 123600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_14(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_14, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06003015 RID: 12309 RVA: 0x00102E70 File Offset: 0x00101070
		// (set) Token: 0x06002FE0 RID: 12256 RVA: 0x00101978 File Offset: 0x000FFB78
		public unsafe float prop_Single_5
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_LinearVelocity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_set_LinearVelocity_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06002FF8 RID: 12280 RVA: 0x00102344 File Offset: 0x00100544
		// (set) Token: 0x06002FE1 RID: 12257 RVA: 0x001019CC File Offset: 0x000FFBCC
		public unsafe Vector2 prop_Vector2_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_Velocity_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_set_Velocity_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002FE2 RID: 12258 RVA: 0x00101A20 File Offset: 0x000FFC20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123600, XrefRangeEnd = 123613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_ClearActive_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FE3 RID: 12259 RVA: 0x00101A64 File Offset: 0x000FFC64
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_15(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_15, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FE4 RID: 12260 RVA: 0x00101AE0 File Offset: 0x000FFCE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123613, XrefRangeEnd = 123614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_16(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_16, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FE5 RID: 12261 RVA: 0x00101B5C File Offset: 0x000FFD5C
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_17(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_17, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06002FE6 RID: 12262 RVA: 0x00101BD8 File Offset: 0x000FFDD8
		public unsafe int prop_Int32_3
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123614, XrefRangeEnd = 123617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_EndDataIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06002FE7 RID: 12263 RVA: 0x00101C28 File Offset: 0x000FFE28
		public unsafe LayoutElement prop_LayoutElement_1
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_LastPadder_Public_get_LayoutElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LayoutElement>(intPtr3) : null;
			}
		}

		// Token: 0x06002FE8 RID: 12264 RVA: 0x00101C80 File Offset: 0x000FFE80
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_18(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_18, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FE9 RID: 12265 RVA: 0x00101CFC File Offset: 0x000FFEFC
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 123649, RefRangeEnd = 123675, XrefRangeStart = 123617, XrefRangeEnd = 123649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnhancedScrollerCellView GetCellView(EnhancedScrollerCellView param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_GetCellView_Public_EnhancedScrollerCellView_EnhancedScrollerCellView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EnhancedScrollerCellView>(intPtr3) : null;
			}
		}

		// Token: 0x06002FEA RID: 12266 RVA: 0x00101D6C File Offset: 0x000FFF6C
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FEB RID: 12267 RVA: 0x00101DBC File Offset: 0x000FFFBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 123709, RefRangeEnd = 123711, XrefRangeStart = 123675, XrefRangeEnd = 123709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FEC RID: 12268 RVA: 0x00101E00 File Offset: 0x00100000
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 123750, RefRangeEnd = 123751, XrefRangeStart = 123711, XrefRangeEnd = 123750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void JumpToDataIndex(int param_1, float param_2 = 0f, float param_3 = 0f, bool param_4 = true, EnhancedScroller.EnumNPublicSealedvaimlispea34eaeaeaeaUnique param_5 = EnhancedScroller.EnumNPublicSealedvaimlispea34eaeaeaeaUnique.immediate, float param_6 = 0f, Action param_7 = null, EnhancedScroller.EnumNPublicSealedvaClUpDo4vUnique param_8 = EnhancedScroller.EnumNPublicSealedvaClUpDo4vUnique.Closest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_4;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_5;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_6;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(param_7);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_8;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_JumpToDataIndex_Public_Void_Int32_Single_Single_Boolean_EnumNPublicSealedvaimlispea34eaeaeaeaUnique_Single_Action_EnumNPublicSealedvaClUpDo4vUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FED RID: 12269 RVA: 0x00101EE0 File Offset: 0x001000E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 123755, RefRangeEnd = 123757, XrefRangeStart = 123751, XrefRangeEnd = 123755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Single_0(float param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FEE RID: 12270 RVA: 0x00101F34 File Offset: 0x00100134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123757, XrefRangeEnd = 123758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_19(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_19, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FEF RID: 12271 RVA: 0x00101FB0 File Offset: 0x001001B0
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_20(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_20, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FF0 RID: 12272 RVA: 0x0010202C File Offset: 0x0010022C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123758, XrefRangeEnd = 123760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FF1 RID: 12273 RVA: 0x00102070 File Offset: 0x00100270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123760, XrefRangeEnd = 123770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FF2 RID: 12274 RVA: 0x001020B4 File Offset: 0x001002B4
		[CallerCount(0)]
		public unsafe float Method_Private_Single_Single_Single_Single_PDM_0(float param_1, float param_2, float param_3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Single_Single_Single_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FF3 RID: 12275 RVA: 0x0010213C File Offset: 0x0010033C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123770, XrefRangeEnd = 123771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_21(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_21, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FF4 RID: 12276 RVA: 0x001021B8 File Offset: 0x001003B8
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_22(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_22, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FF5 RID: 12277 RVA: 0x00102234 File Offset: 0x00100434
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_23(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_23, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06002FF6 RID: 12278 RVA: 0x001022B0 File Offset: 0x001004B0
		public unsafe int prop_Int32_4
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 123774, RefRangeEnd = 123775, XrefRangeStart = 123771, XrefRangeEnd = 123774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_NumberOfCells_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FF7 RID: 12279 RVA: 0x00102300 File Offset: 0x00100500
		[CallerCount(0)]
		public unsafe void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_OnValidate_Private_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FF9 RID: 12281 RVA: 0x00102394 File Offset: 0x00100594
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_24(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_24, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FFA RID: 12282 RVA: 0x00102410 File Offset: 0x00100610
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123775, XrefRangeEnd = 123776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_25(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_25, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FFB RID: 12283 RVA: 0x0010248C File Offset: 0x0010068C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 123782, RefRangeEnd = 123789, XrefRangeStart = 123776, XrefRangeEnd = 123782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetScrollPositionForCellViewIndex(int param_1, EnhancedScroller.EnumNPublicSealedvaBeAf3vUnique param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_GetScrollPositionForCellViewIndex_Public_Single_Int32_EnumNPublicSealedvaBeAf3vUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FFC RID: 12284 RVA: 0x00102504 File Offset: 0x00100704
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123789, XrefRangeEnd = 123792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_26(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_26, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FFD RID: 12285 RVA: 0x00102580 File Offset: 0x00100780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123792, XrefRangeEnd = 123836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Int32_EnumNPrivateSealedvaFiLa3vUnique_PDM_0(int param_1, EnhancedScroller.EnumNPrivateSealedvaFiLa3vUnique param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_Int32_EnumNPrivateSealedvaFiLa3vUnique_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FFE RID: 12286 RVA: 0x001025E8 File Offset: 0x001007E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 123843, RefRangeEnd = 123845, XrefRangeStart = 123836, XrefRangeEnd = 123843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_byref_Int32_byref_Int32_0(out int param_1, out int param_2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FFF RID: 12287 RVA: 0x00102654 File Offset: 0x00100854
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123845, XrefRangeEnd = 123846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_27(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_27, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003000 RID: 12288 RVA: 0x001026D0 File Offset: 0x001008D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123846, XrefRangeEnd = 123856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_OnEnable_Private_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003001 RID: 12289 RVA: 0x00102714 File Offset: 0x00100914
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_28(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_28, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003002 RID: 12290 RVA: 0x00102790 File Offset: 0x00100990
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 123901, RefRangeEnd = 123904, XrefRangeStart = 123856, XrefRangeEnd = 123901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_Int32_EnumNPrivateSealedvaFiLa3vUnique_0(int param_1, EnhancedScroller.EnumNPrivateSealedvaFiLa3vUnique param_2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_Int32_EnumNPrivateSealedvaFiLa3vUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003003 RID: 12291 RVA: 0x001027F8 File Offset: 0x001009F8
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 123905, RefRangeEnd = 123920, XrefRangeStart = 123904, XrefRangeEnd = 123905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Public_Void_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0(InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Public_Void_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003004 RID: 12292 RVA: 0x00102854 File Offset: 0x00100A54
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_29(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_29, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003005 RID: 12293 RVA: 0x001028D0 File Offset: 0x00100AD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123920, XrefRangeEnd = 123945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearAll()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_ClearAll_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003006 RID: 12294 RVA: 0x00102914 File Offset: 0x00100B14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123945, XrefRangeEnd = 123963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float Method_Private_Single_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Single_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003007 RID: 12295 RVA: 0x00102964 File Offset: 0x00100B64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123963, XrefRangeEnd = 123967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ToggleLoop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_ToggleLoop_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06003008 RID: 12296 RVA: 0x001029A8 File Offset: 0x00100BA8
		public unsafe RectTransform prop_RectTransform_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_Container_Public_get_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
			}
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06003009 RID: 12297 RVA: 0x00102A00 File Offset: 0x00100C00
		public unsafe float prop_Single_3
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 123971, RefRangeEnd = 123984, XrefRangeStart = 123967, XrefRangeEnd = 123971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_ScrollSize_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600300A RID: 12298 RVA: 0x00102A50 File Offset: 0x00100C50
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_30(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_30, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x0600300B RID: 12299 RVA: 0x00102ACC File Offset: 0x00100CCC
		public unsafe int prop_Int32_1
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_EndCellViewIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600300C RID: 12300 RVA: 0x00102B1C File Offset: 0x00100D1C
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_31(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_31, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600300D RID: 12301 RVA: 0x00102B98 File Offset: 0x00100D98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123984, XrefRangeEnd = 123986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_32(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_32, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600300E RID: 12302 RVA: 0x00102C14 File Offset: 0x00100E14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123986, XrefRangeEnd = 123987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_33(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_33, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600300F RID: 12303 RVA: 0x00102C90 File Offset: 0x00100E90
		[CallerCount(122)]
		[CachedScanResults(RefRangeStart = 124012, RefRangeEnd = 124134, XrefRangeStart = 123987, XrefRangeEnd = 124012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReloadData(float param_1 = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_ReloadData_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003010 RID: 12304 RVA: 0x00102CE4 File Offset: 0x00100EE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124134, XrefRangeEnd = 124141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Update_Private_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003011 RID: 12305 RVA: 0x00102D28 File Offset: 0x00100F28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 124158, RefRangeEnd = 124159, XrefRangeStart = 124141, XrefRangeEnd = 124158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Snap()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Snap_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003012 RID: 12306 RVA: 0x00102D6C File Offset: 0x00100F6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124159, XrefRangeEnd = 124163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshActiveCellViews()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_RefreshActiveCellViews_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003013 RID: 12307 RVA: 0x00102DB0 File Offset: 0x00100FB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124163, XrefRangeEnd = 124165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_LateUpdate_Private_Void_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x00102DF4 File Offset: 0x00100FF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124165, XrefRangeEnd = 124166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_34(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_34, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06003016 RID: 12310 RVA: 0x00102EC0 File Offset: 0x001010C0
		// (set) Token: 0x0600301C RID: 12316 RVA: 0x00103128 File Offset: 0x00101328
		public unsafe EnhancedScroller.EnumNPublicSealedvaOnAlNe4vUnique prop_EnumNPublicSealedvaOnAlNe4vUnique_0
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_ScrollbarVisibility_Public_get_EnumNPublicSealedvaOnAlNe4vUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 124210, RefRangeEnd = 124215, XrefRangeStart = 124200, XrefRangeEnd = 124210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_set_ScrollbarVisibility_Public_set_Void_EnumNPublicSealedvaOnAlNe4vUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003017 RID: 12311 RVA: 0x00102F10 File Offset: 0x00101110
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 124175, RefRangeEnd = 124181, XrefRangeStart = 124167, XrefRangeEnd = 124175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Method_Private_Int32_Single_Int32_Int32_0(float param_1, int param_2, int param_3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Int32_Single_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x00102F98 File Offset: 0x00101198
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_35(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_35, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003019 RID: 12313 RVA: 0x00103014 File Offset: 0x00101214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124181, XrefRangeEnd = 124189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600301B RID: 12315 RVA: 0x001030AC File Offset: 0x001012AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124199, XrefRangeEnd = 124200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_36(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_36, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600301D RID: 12317 RVA: 0x0010317C File Offset: 0x0010137C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 124221, RefRangeEnd = 124226, XrefRangeStart = 124215, XrefRangeEnd = 124221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnhancedScrollerCellView Method_Public_EnhancedScrollerCellView_Int32_PDM_0(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Public_EnhancedScrollerCellView_Int32_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EnhancedScrollerCellView>(intPtr3) : null;
			}
		}

		// Token: 0x0600301E RID: 12318 RVA: 0x001031E4 File Offset: 0x001013E4
		[CallerCount(0)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_0(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600301F RID: 12319 RVA: 0x00103240 File Offset: 0x00101440
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Public_Boolean_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003020 RID: 12320 RVA: 0x00103290 File Offset: 0x00101490
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnhancedScroller.EnumNPublicSealedvaOnAlNe4vUnique Method_Public_EnumNPublicSealedvaOnAlNe4vUnique_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Public_EnumNPublicSealedvaOnAlNe4vUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003021 RID: 12321 RVA: 0x001032E0 File Offset: 0x001014E0
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_37(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_37, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06003022 RID: 12322 RVA: 0x0010335C File Offset: 0x0010155C
		public unsafe int prop_Int32_2
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124226, XrefRangeEnd = 124229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_get_StartDataIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003023 RID: 12323 RVA: 0x001033AC File Offset: 0x001015AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124229, XrefRangeEnd = 124232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_38(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_38, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003024 RID: 12324 RVA: 0x00103428 File Offset: 0x00101628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124232, XrefRangeEnd = 124233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_39(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_39, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003026 RID: 12326 RVA: 0x00103500 File Offset: 0x00101700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124233, XrefRangeEnd = 124235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_40(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_40, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003027 RID: 12327 RVA: 0x0010357C File Offset: 0x0010177C
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_41(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_41, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003028 RID: 12328 RVA: 0x001035F8 File Offset: 0x001017F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124235, XrefRangeEnd = 124261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnhancedScroller()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003029 RID: 12329 RVA: 0x00103644 File Offset: 0x00101844
		[CallerCount(0)]
		public unsafe static float Method_Private_Static_Single_Single_Single_Single_PDM_42(float param_0, float param_1, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_42, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600302A RID: 12330 RVA: 0x001036C0 File Offset: 0x001018C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 124261, XrefRangeEnd = 124273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Method_Private_Void_PDM_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600302B RID: 12331 RVA: 0x00103704 File Offset: 0x00101904
		[CallerCount(0)]
		public unsafe bool Method_Public_Boolean_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.NativeMethodInfoPtr_Method_Public_Boolean_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600302D RID: 12333 RVA: 0x001037A4 File Offset: 0x001019A4
		// Note: this type is marked as 'beforefieldinit'.
		static EnhancedScroller()
		{
			Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "EnhancedUI.EnhancedScroller", "EnhancedScroller");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr);
			EnhancedScroller.NativeFieldInfoPtr_scrollDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "scrollDirection");
			EnhancedScroller.NativeFieldInfoPtr_spacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "spacing");
			EnhancedScroller.NativeFieldInfoPtr_padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "padding");
			EnhancedScroller.NativeFieldInfoPtr_loop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "loop");
			EnhancedScroller.NativeFieldInfoPtr_loopWhileDragging = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "loopWhileDragging");
			EnhancedScroller.NativeFieldInfoPtr_maxVelocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "maxVelocity");
			EnhancedScroller.NativeFieldInfoPtr_scrollbarVisibility = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "scrollbarVisibility");
			EnhancedScroller.NativeFieldInfoPtr_snapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "snapping");
			EnhancedScroller.NativeFieldInfoPtr_snapVelocityThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "snapVelocityThreshold");
			EnhancedScroller.NativeFieldInfoPtr_snapWatchOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "snapWatchOffset");
			EnhancedScroller.NativeFieldInfoPtr_snapJumpToOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "snapJumpToOffset");
			EnhancedScroller.NativeFieldInfoPtr_snapCellCenterOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "snapCellCenterOffset");
			EnhancedScroller.NativeFieldInfoPtr_snapUseCellSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "snapUseCellSpacing");
			EnhancedScroller.NativeFieldInfoPtr_snapTweenType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "snapTweenType");
			EnhancedScroller.NativeFieldInfoPtr_snapTweenTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "snapTweenTime");
			EnhancedScroller.NativeFieldInfoPtr_snapWhileDragging = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "snapWhileDragging");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "NNPNIKGFBCP");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "OKPHCDPMKDN");
			EnhancedScroller.NativeFieldInfoPtr_cellViewVisibilityChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "cellViewVisibilityChanged");
			EnhancedScroller.NativeFieldInfoPtr_cellViewWillRecycle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "cellViewWillRecycle");
			EnhancedScroller.NativeFieldInfoPtr_scrollerScrolled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "scrollerScrolled");
			EnhancedScroller.NativeFieldInfoPtr_scrollerSnapped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "scrollerSnapped");
			EnhancedScroller.NativeFieldInfoPtr_scrollerScrollingChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "scrollerScrollingChanged");
			EnhancedScroller.NativeFieldInfoPtr_scrollerTweeningChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "scrollerTweeningChanged");
			EnhancedScroller.NativeFieldInfoPtr_cellViewInstantiated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "cellViewInstantiated");
			EnhancedScroller.NativeFieldInfoPtr_cellViewReused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "cellViewReused");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "<CLEKMKJOFHD>k__BackingField");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "<KKADMEMKIGH>k__BackingField");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "OKLPILJKAPB");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "BCJBDPMLBEA");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_ScrollRect_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "LCFAPOEKANP");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_RectTransform_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "KIJEPJGIDGI");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Scrollbar_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "LLEEBGBFLOO");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_RectTransform_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "IGNAILDMFCL");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_HorizontalOrVerticalLayoutGroup_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "DICNGLLCDCH");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "LPMCGOJPDEI");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "FDCPDBINCKI");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "GPPJKCKDMKD");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_EnhancedScrollerCellView_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "DMBBAAKBNDK");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_LayoutElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "MGENMNHDJLF");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_LayoutElement_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "KOGNGIAHHAK");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_RectTransform_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "OJHBOGBAMOO");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "AKPFFPMLFEM");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "CKOKCIHKCIC");
			EnhancedScroller.NativeFieldInfoPtr__scrollPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "_scrollPosition");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_EnhancedScrollerCellView_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "EEFOHGCDFPP");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "DFFNIFGHJEP");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "KLKAHPDDDNE");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "CFMGKKHFNLH");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "MBLMEBAMBKN");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "BMAOGPHDAAD");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "JCPPDDCAGAC");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "FOKFDMEGALD");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "FKLDKEDMFAL");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "OJBFOCGHIIN");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "BNDEKAEONNP");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "KBPHAAOCKLM");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "BMNPGPCEGEK");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "IOFFHHCEAJA");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "DBDJGIJAMJM");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_EnumNPublicSealedvaOnAlNe4vUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "DDILFIGBMPA");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "CIFJOGFKMLO");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "DBAOJEICPPN");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "CDDDLIJMOKA");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "OGKKODAGNGL");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "MCCELPPMBOG");
			EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "KOCNOKDJIND");
			EnhancedScroller.NativeMethodInfoPtr_GetCellViewIndexAtPosition_Public_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670841);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670842);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670843);
			EnhancedScroller.NativeMethodInfoPtr_set_Loop_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670844);
			EnhancedScroller.NativeMethodInfoPtr_GetScrollPositionForDataIndex_Public_Single_Int32_EnumNPublicSealedvaBeAf3vUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670845);
			EnhancedScroller.NativeMethodInfoPtr_get_ScrollRect_Public_get_ScrollRect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670846);
			EnhancedScroller.NativeMethodInfoPtr_set_lookAheadAfter_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670847);
			EnhancedScroller.NativeMethodInfoPtr_GetCellViewAtDataIndex_Public_EnhancedScrollerCellView_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670848);
			EnhancedScroller.NativeMethodInfoPtr_get_StartCellViewIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670849);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670850);
			EnhancedScroller.NativeMethodInfoPtr_Method_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670851);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670852);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_IEnumerator_EnumNPublicSealedvaimlispea34eaeaeaeaUnique_Single_Single_Single_Action_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670853);
			EnhancedScroller.NativeMethodInfoPtr_OnDisable_Private_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670854);
			EnhancedScroller.NativeMethodInfoPtr_OnEndDrag_Public_Virtual_Final_New_Void_PointerEventData_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670855);
			EnhancedScroller.NativeMethodInfoPtr_get_ScrollPosition_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670856);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670857);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670858);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670859);
			EnhancedScroller.NativeMethodInfoPtr_get_ScrollRectSize_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670860);
			EnhancedScroller.NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670861);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_IEnumerator_EnumNPublicSealedvaimlispea34eaeaeaeaUnique_Single_Single_Single_Action_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670862);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670863);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670864);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670865);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670866);
			EnhancedScroller.NativeMethodInfoPtr_IgnoreLoopJump_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670867);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670868);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670869);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_EnhancedScrollerCellView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670870);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670871);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670872);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Int32_Single_Int32_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670873);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670874);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670875);
			EnhancedScroller.NativeMethodInfoPtr_ClearRecycled_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670876);
			EnhancedScroller.NativeMethodInfoPtr_get_FirstPadder_Public_get_LayoutElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670877);
			EnhancedScroller.NativeMethodInfoPtr_SetScrollPositionImmediately_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670878);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670879);
			EnhancedScroller.NativeMethodInfoPtr_Method_Public_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670880);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670881);
			EnhancedScroller.NativeMethodInfoPtr_get_Loop_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670882);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670883);
			EnhancedScroller.NativeMethodInfoPtr_get_lookAheadAfter_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670884);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670885);
			EnhancedScroller.NativeMethodInfoPtr_Method_Public_Void_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670886);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_set_Void_Boolean_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670887);
			EnhancedScroller.NativeMethodInfoPtr_get_lookAheadBefore_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670888);
			EnhancedScroller.NativeMethodInfoPtr_set_lookAheadBefore_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670889);
			EnhancedScroller.NativeMethodInfoPtr_Awake_Private_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670890);
			EnhancedScroller.NativeMethodInfoPtr_get_Delegate_Public_get_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670891);
			EnhancedScroller.NativeMethodInfoPtr_Method_Public_LayoutElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670892);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_EnhancedScrollerCellView_EnhancedScrollerCellView_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670893);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670894);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_Vector2_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670895);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670896);
			EnhancedScroller.NativeMethodInfoPtr_OnBeginDrag_Public_Virtual_Final_New_Void_PointerEventData_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670897);
			EnhancedScroller.NativeMethodInfoPtr_get_NormalizedScrollPosition_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670898);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670899);
			EnhancedScroller.NativeMethodInfoPtr_get_IsScrolling_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670900);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670901);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670902);
			EnhancedScroller.NativeMethodInfoPtr_set_LinearVelocity_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670903);
			EnhancedScroller.NativeMethodInfoPtr_set_Velocity_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670904);
			EnhancedScroller.NativeMethodInfoPtr_ClearActive_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670905);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670906);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670907);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670908);
			EnhancedScroller.NativeMethodInfoPtr_get_EndDataIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670909);
			EnhancedScroller.NativeMethodInfoPtr_get_LastPadder_Public_get_LayoutElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670910);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670911);
			EnhancedScroller.NativeMethodInfoPtr_GetCellView_Public_EnhancedScrollerCellView_EnhancedScrollerCellView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670912);
			EnhancedScroller.NativeMethodInfoPtr_Method_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670913);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670914);
			EnhancedScroller.NativeMethodInfoPtr_JumpToDataIndex_Public_Void_Int32_Single_Single_Boolean_EnumNPublicSealedvaimlispea34eaeaeaeaUnique_Single_Action_EnumNPublicSealedvaClUpDo4vUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670915);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670916);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670917);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670918);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670919);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670920);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Single_Single_Single_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670921);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670922);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_22 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670923);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_23 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670924);
			EnhancedScroller.NativeMethodInfoPtr_get_NumberOfCells_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670925);
			EnhancedScroller.NativeMethodInfoPtr_OnValidate_Private_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670926);
			EnhancedScroller.NativeMethodInfoPtr_get_Velocity_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670927);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_24 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670928);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_25 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670929);
			EnhancedScroller.NativeMethodInfoPtr_GetScrollPositionForCellViewIndex_Public_Single_Int32_EnumNPublicSealedvaBeAf3vUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670930);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_26 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670931);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_Int32_EnumNPrivateSealedvaFiLa3vUnique_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670932);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670933);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_27 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670934);
			EnhancedScroller.NativeMethodInfoPtr_OnEnable_Private_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670935);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_28 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670936);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_Int32_EnumNPrivateSealedvaFiLa3vUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670937);
			EnhancedScroller.NativeMethodInfoPtr_Method_Public_Void_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670938);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_29 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670939);
			EnhancedScroller.NativeMethodInfoPtr_ClearAll_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670940);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Single_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670941);
			EnhancedScroller.NativeMethodInfoPtr_ToggleLoop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670942);
			EnhancedScroller.NativeMethodInfoPtr_get_Container_Public_get_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670943);
			EnhancedScroller.NativeMethodInfoPtr_get_ScrollSize_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670944);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_30 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670945);
			EnhancedScroller.NativeMethodInfoPtr_get_EndCellViewIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670946);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_31 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670947);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_32 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670948);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_33 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670949);
			EnhancedScroller.NativeMethodInfoPtr_ReloadData_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670950);
			EnhancedScroller.NativeMethodInfoPtr_Update_Private_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670951);
			EnhancedScroller.NativeMethodInfoPtr_Snap_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670952);
			EnhancedScroller.NativeMethodInfoPtr_RefreshActiveCellViews_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670953);
			EnhancedScroller.NativeMethodInfoPtr_LateUpdate_Private_Void_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670954);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_34 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670955);
			EnhancedScroller.NativeMethodInfoPtr_get_LinearVelocity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670956);
			EnhancedScroller.NativeMethodInfoPtr_get_ScrollbarVisibility_Public_get_EnumNPublicSealedvaOnAlNe4vUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670957);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Int32_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670958);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_35 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670959);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670960);
			EnhancedScroller.NativeMethodInfoPtr_set_ScrollPosition_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670961);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_36 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670962);
			EnhancedScroller.NativeMethodInfoPtr_set_ScrollbarVisibility_Public_set_Void_EnumNPublicSealedvaOnAlNe4vUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670963);
			EnhancedScroller.NativeMethodInfoPtr_Method_Public_EnhancedScrollerCellView_Int32_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670964);
			EnhancedScroller.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670965);
			EnhancedScroller.NativeMethodInfoPtr_Method_Public_Boolean_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670966);
			EnhancedScroller.NativeMethodInfoPtr_Method_Public_EnumNPublicSealedvaOnAlNe4vUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670967);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_37 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670968);
			EnhancedScroller.NativeMethodInfoPtr_get_StartDataIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670969);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_38 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670970);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_39 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670971);
			EnhancedScroller.NativeMethodInfoPtr_set_Delegate_Public_set_Void_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670972);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_40 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670973);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_41 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670974);
			EnhancedScroller.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670975);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_42 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670976);
			EnhancedScroller.NativeMethodInfoPtr_Method_Private_Void_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670977);
			EnhancedScroller.NativeMethodInfoPtr_Method_Public_Boolean_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670978);
			EnhancedScroller.NativeMethodInfoPtr_get_IsTweening_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, 100670979);
		}

		// Token: 0x0600302E RID: 12334 RVA: 0x000057FC File Offset: 0x000039FC
		public EnhancedScroller(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x0600302F RID: 12335 RVA: 0x001047EC File Offset: 0x001029EC
		// (set) Token: 0x06003030 RID: 12336 RVA: 0x00104814 File Offset: 0x00102A14
		public unsafe EnhancedScroller.EnumNPublicSealedvaVeHo3vUnique scrollDirection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_scrollDirection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_scrollDirection)) = value;
			}
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06003031 RID: 12337 RVA: 0x00104838 File Offset: 0x00102A38
		// (set) Token: 0x06003032 RID: 12338 RVA: 0x00104860 File Offset: 0x00102A60
		public unsafe float spacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_spacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_spacing)) = value;
			}
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06003033 RID: 12339 RVA: 0x00104884 File Offset: 0x00102A84
		// (set) Token: 0x06003034 RID: 12340 RVA: 0x001048B8 File Offset: 0x00102AB8
		public unsafe RectOffset padding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_padding);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectOffset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_padding), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06003035 RID: 12341 RVA: 0x001048E0 File Offset: 0x00102AE0
		// (set) Token: 0x06003036 RID: 12342 RVA: 0x00104908 File Offset: 0x00102B08
		public unsafe bool loop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_loop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_loop)) = value;
			}
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06003037 RID: 12343 RVA: 0x0010492C File Offset: 0x00102B2C
		// (set) Token: 0x06003038 RID: 12344 RVA: 0x00104954 File Offset: 0x00102B54
		public unsafe bool loopWhileDragging
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_loopWhileDragging);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_loopWhileDragging)) = value;
			}
		}

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06003039 RID: 12345 RVA: 0x00104978 File Offset: 0x00102B78
		// (set) Token: 0x0600303A RID: 12346 RVA: 0x001049A0 File Offset: 0x00102BA0
		public unsafe float maxVelocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_maxVelocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_maxVelocity)) = value;
			}
		}

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x0600303B RID: 12347 RVA: 0x001049C4 File Offset: 0x00102BC4
		// (set) Token: 0x0600303C RID: 12348 RVA: 0x001049EC File Offset: 0x00102BEC
		public unsafe EnhancedScroller.EnumNPublicSealedvaOnAlNe4vUnique scrollbarVisibility
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_scrollbarVisibility);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_scrollbarVisibility)) = value;
			}
		}

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x0600303D RID: 12349 RVA: 0x00104A10 File Offset: 0x00102C10
		// (set) Token: 0x0600303E RID: 12350 RVA: 0x00104A38 File Offset: 0x00102C38
		public unsafe bool snapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapping)) = value;
			}
		}

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x0600303F RID: 12351 RVA: 0x00104A5C File Offset: 0x00102C5C
		// (set) Token: 0x06003040 RID: 12352 RVA: 0x00104A84 File Offset: 0x00102C84
		public unsafe float snapVelocityThreshold
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapVelocityThreshold);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapVelocityThreshold)) = value;
			}
		}

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06003041 RID: 12353 RVA: 0x00104AA8 File Offset: 0x00102CA8
		// (set) Token: 0x06003042 RID: 12354 RVA: 0x00104AD0 File Offset: 0x00102CD0
		public unsafe float snapWatchOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapWatchOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapWatchOffset)) = value;
			}
		}

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06003043 RID: 12355 RVA: 0x00104AF4 File Offset: 0x00102CF4
		// (set) Token: 0x06003044 RID: 12356 RVA: 0x00104B1C File Offset: 0x00102D1C
		public unsafe float snapJumpToOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapJumpToOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapJumpToOffset)) = value;
			}
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06003045 RID: 12357 RVA: 0x00104B40 File Offset: 0x00102D40
		// (set) Token: 0x06003046 RID: 12358 RVA: 0x00104B68 File Offset: 0x00102D68
		public unsafe float snapCellCenterOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapCellCenterOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapCellCenterOffset)) = value;
			}
		}

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06003047 RID: 12359 RVA: 0x00104B8C File Offset: 0x00102D8C
		// (set) Token: 0x06003048 RID: 12360 RVA: 0x00104BB4 File Offset: 0x00102DB4
		public unsafe bool snapUseCellSpacing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapUseCellSpacing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapUseCellSpacing)) = value;
			}
		}

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06003049 RID: 12361 RVA: 0x00104BD8 File Offset: 0x00102DD8
		// (set) Token: 0x0600304A RID: 12362 RVA: 0x00104C00 File Offset: 0x00102E00
		public unsafe EnhancedScroller.EnumNPublicSealedvaimlispea34eaeaeaeaUnique snapTweenType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapTweenType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapTweenType)) = value;
			}
		}

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x0600304B RID: 12363 RVA: 0x00104C24 File Offset: 0x00102E24
		// (set) Token: 0x0600304C RID: 12364 RVA: 0x00104C4C File Offset: 0x00102E4C
		public unsafe float snapTweenTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapTweenTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapTweenTime)) = value;
			}
		}

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x0600304D RID: 12365 RVA: 0x00104C70 File Offset: 0x00102E70
		// (set) Token: 0x0600304E RID: 12366 RVA: 0x00104C98 File Offset: 0x00102E98
		public unsafe bool snapWhileDragging
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapWhileDragging);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_snapWhileDragging)) = value;
			}
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x0600304F RID: 12367 RVA: 0x00104CBC File Offset: 0x00102EBC
		// (set) Token: 0x06003050 RID: 12368 RVA: 0x00104CE4 File Offset: 0x00102EE4
		public unsafe float field_Private_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_0)) = value;
			}
		}

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06003051 RID: 12369 RVA: 0x00104D08 File Offset: 0x00102F08
		// (set) Token: 0x06003052 RID: 12370 RVA: 0x00104D30 File Offset: 0x00102F30
		public unsafe float field_Private_Single_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_1)) = value;
			}
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06003053 RID: 12371 RVA: 0x00104D54 File Offset: 0x00102F54
		// (set) Token: 0x06003054 RID: 12372 RVA: 0x00104D88 File Offset: 0x00102F88
		public unsafe MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1 cellViewVisibilityChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_cellViewVisibilityChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe1>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_cellViewVisibilityChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06003055 RID: 12373 RVA: 0x00104DB0 File Offset: 0x00102FB0
		// (set) Token: 0x06003056 RID: 12374 RVA: 0x00104DE4 File Offset: 0x00102FE4
		public unsafe MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0 cellViewWillRecycle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_cellViewWillRecycle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MulticastDelegatePublicSealedVoEnFIVoObCBInIKInBe0>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_cellViewWillRecycle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06003057 RID: 12375 RVA: 0x00104E0C File Offset: 0x0010300C
		// (set) Token: 0x06003058 RID: 12376 RVA: 0x00104E40 File Offset: 0x00103040
		public unsafe MulticastDelegatePublicSealedVoEnVeSiUnique scrollerScrolled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_scrollerScrolled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MulticastDelegatePublicSealedVoEnVeSiUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_scrollerScrolled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06003059 RID: 12377 RVA: 0x00104E68 File Offset: 0x00103068
		// (set) Token: 0x0600305A RID: 12378 RVA: 0x00104E9C File Offset: 0x0010309C
		public unsafe MulticastDelegatePublicSealedVoEnInInEnUnique scrollerSnapped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_scrollerSnapped);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MulticastDelegatePublicSealedVoEnInInEnUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_scrollerSnapped), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x0600305B RID: 12379 RVA: 0x00104EC4 File Offset: 0x001030C4
		// (set) Token: 0x0600305C RID: 12380 RVA: 0x00104EF8 File Offset: 0x001030F8
		public unsafe MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1 scrollerScrollingChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_scrollerScrollingChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn1>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_scrollerScrollingChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x0600305D RID: 12381 RVA: 0x00104F20 File Offset: 0x00103120
		// (set) Token: 0x0600305E RID: 12382 RVA: 0x00104F54 File Offset: 0x00103154
		public unsafe MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0 scrollerTweeningChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_scrollerTweeningChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MulticastDelegatePublicSealedVoEnBoFIVoObCBInIPIn0>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_scrollerTweeningChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x0600305F RID: 12383 RVA: 0x00104F7C File Offset: 0x0010317C
		// (set) Token: 0x06003060 RID: 12384 RVA: 0x00104FB0 File Offset: 0x001031B0
		public unsafe MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0 cellViewInstantiated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_cellViewInstantiated);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn0>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_cellViewInstantiated), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06003061 RID: 12385 RVA: 0x00104FD8 File Offset: 0x001031D8
		// (set) Token: 0x06003062 RID: 12386 RVA: 0x0010500C File Offset: 0x0010320C
		public unsafe MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1 cellViewReused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_cellViewReused);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MulticastDelegatePublicSealedVoEnFIEnVoObCBInIPIn1>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_cellViewReused), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06003063 RID: 12387 RVA: 0x00105034 File Offset: 0x00103234
		// (set) Token: 0x06003064 RID: 12388 RVA: 0x0010505C File Offset: 0x0010325C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06003065 RID: 12389 RVA: 0x00105080 File Offset: 0x00103280
		// (set) Token: 0x06003066 RID: 12390 RVA: 0x001050A8 File Offset: 0x001032A8
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06003067 RID: 12391 RVA: 0x001050CC File Offset: 0x001032CC
		// (set) Token: 0x06003068 RID: 12392 RVA: 0x001050F4 File Offset: 0x001032F4
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06003069 RID: 12393 RVA: 0x00105118 File Offset: 0x00103318
		// (set) Token: 0x0600306A RID: 12394 RVA: 0x00105140 File Offset: 0x00103340
		public unsafe bool field_Private_Boolean_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
			}
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x0600306B RID: 12395 RVA: 0x00105164 File Offset: 0x00103364
		// (set) Token: 0x0600306C RID: 12396 RVA: 0x00105198 File Offset: 0x00103398
		public unsafe ScrollRect field_Private_ScrollRect_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_ScrollRect_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScrollRect>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_ScrollRect_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x0600306D RID: 12397 RVA: 0x001051C0 File Offset: 0x001033C0
		// (set) Token: 0x0600306E RID: 12398 RVA: 0x001051F4 File Offset: 0x001033F4
		public unsafe RectTransform field_Private_RectTransform_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_RectTransform_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_RectTransform_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x0600306F RID: 12399 RVA: 0x0010521C File Offset: 0x0010341C
		// (set) Token: 0x06003070 RID: 12400 RVA: 0x00105250 File Offset: 0x00103450
		public unsafe Scrollbar field_Private_Scrollbar_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Scrollbar_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Scrollbar>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Scrollbar_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06003071 RID: 12401 RVA: 0x00105278 File Offset: 0x00103478
		// (set) Token: 0x06003072 RID: 12402 RVA: 0x001052AC File Offset: 0x001034AC
		public unsafe RectTransform field_Private_RectTransform_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_RectTransform_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_RectTransform_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06003073 RID: 12403 RVA: 0x001052D4 File Offset: 0x001034D4
		// (set) Token: 0x06003074 RID: 12404 RVA: 0x00105308 File Offset: 0x00103508
		public unsafe HorizontalOrVerticalLayoutGroup field_Private_HorizontalOrVerticalLayoutGroup_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_HorizontalOrVerticalLayoutGroup_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HorizontalOrVerticalLayoutGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_HorizontalOrVerticalLayoutGroup_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06003075 RID: 12405 RVA: 0x00105330 File Offset: 0x00103530
		// (set) Token: 0x06003076 RID: 12406 RVA: 0x00105364 File Offset: 0x00103564
		public unsafe InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique field_Private_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06003077 RID: 12407 RVA: 0x0010538C File Offset: 0x0010358C
		// (set) Token: 0x06003078 RID: 12408 RVA: 0x001053B4 File Offset: 0x001035B4
		public unsafe bool field_Private_Boolean_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_4)) = value;
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06003079 RID: 12409 RVA: 0x001053D8 File Offset: 0x001035D8
		// (set) Token: 0x0600307A RID: 12410 RVA: 0x00105400 File Offset: 0x00103600
		public unsafe bool field_Private_Boolean_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_5)) = value;
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x0600307B RID: 12411 RVA: 0x00105424 File Offset: 0x00103624
		// (set) Token: 0x0600307C RID: 12412 RVA: 0x00105458 File Offset: 0x00103658
		public unsafe ObjectPublicTBIInLHGPTUnique<EnhancedScrollerCellView> field_Private_ObjectPublicTBIInLHGPTUnique_1_EnhancedScrollerCellView_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_EnhancedScrollerCellView_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicTBIInLHGPTUnique<EnhancedScrollerCellView>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_EnhancedScrollerCellView_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x0600307D RID: 12413 RVA: 0x00105480 File Offset: 0x00103680
		// (set) Token: 0x0600307E RID: 12414 RVA: 0x001054B4 File Offset: 0x001036B4
		public unsafe LayoutElement field_Private_LayoutElement_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_LayoutElement_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LayoutElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_LayoutElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x0600307F RID: 12415 RVA: 0x001054DC File Offset: 0x001036DC
		// (set) Token: 0x06003080 RID: 12416 RVA: 0x00105510 File Offset: 0x00103710
		public unsafe LayoutElement field_Private_LayoutElement_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_LayoutElement_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LayoutElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_LayoutElement_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06003081 RID: 12417 RVA: 0x00105538 File Offset: 0x00103738
		// (set) Token: 0x06003082 RID: 12418 RVA: 0x0010556C File Offset: 0x0010376C
		public unsafe RectTransform field_Private_RectTransform_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_RectTransform_2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_RectTransform_2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06003083 RID: 12419 RVA: 0x00105594 File Offset: 0x00103794
		// (set) Token: 0x06003084 RID: 12420 RVA: 0x001055C8 File Offset: 0x001037C8
		public unsafe ObjectPublicTBIInLHGPTUnique<float> field_Private_ObjectPublicTBIInLHGPTUnique_1_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_Single_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicTBIInLHGPTUnique<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_Single_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06003085 RID: 12421 RVA: 0x001055F0 File Offset: 0x001037F0
		// (set) Token: 0x06003086 RID: 12422 RVA: 0x00105624 File Offset: 0x00103824
		public unsafe ObjectPublicTBIInLHGPTUnique<float> field_Private_ObjectPublicTBIInLHGPTUnique_1_Single_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_Single_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicTBIInLHGPTUnique<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_Single_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06003087 RID: 12423 RVA: 0x0010564C File Offset: 0x0010384C
		// (set) Token: 0x06003088 RID: 12424 RVA: 0x00105674 File Offset: 0x00103874
		public unsafe float _scrollPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr__scrollPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr__scrollPosition)) = value;
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06003089 RID: 12425 RVA: 0x00105698 File Offset: 0x00103898
		// (set) Token: 0x0600308A RID: 12426 RVA: 0x001056CC File Offset: 0x001038CC
		public unsafe ObjectPublicTBIInLHGPTUnique<EnhancedScrollerCellView> field_Private_ObjectPublicTBIInLHGPTUnique_1_EnhancedScrollerCellView_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_EnhancedScrollerCellView_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicTBIInLHGPTUnique<EnhancedScrollerCellView>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_EnhancedScrollerCellView_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x0600308B RID: 12427 RVA: 0x001056F4 File Offset: 0x001038F4
		// (set) Token: 0x0600308C RID: 12428 RVA: 0x0010571C File Offset: 0x0010391C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x0600308D RID: 12429 RVA: 0x00105740 File Offset: 0x00103940
		// (set) Token: 0x0600308E RID: 12430 RVA: 0x00105768 File Offset: 0x00103968
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x0600308F RID: 12431 RVA: 0x0010578C File Offset: 0x0010398C
		// (set) Token: 0x06003090 RID: 12432 RVA: 0x001057B4 File Offset: 0x001039B4
		public unsafe int field_Private_Int32_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06003091 RID: 12433 RVA: 0x001057D8 File Offset: 0x001039D8
		// (set) Token: 0x06003092 RID: 12434 RVA: 0x00105800 File Offset: 0x00103A00
		public unsafe int field_Private_Int32_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_3)) = value;
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06003093 RID: 12435 RVA: 0x00105824 File Offset: 0x00103A24
		// (set) Token: 0x06003094 RID: 12436 RVA: 0x0010584C File Offset: 0x00103A4C
		public unsafe float field_Private_Single_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_2)) = value;
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06003095 RID: 12437 RVA: 0x00105870 File Offset: 0x00103A70
		// (set) Token: 0x06003096 RID: 12438 RVA: 0x00105898 File Offset: 0x00103A98
		public unsafe float field_Private_Single_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_3)) = value;
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06003097 RID: 12439 RVA: 0x001058BC File Offset: 0x00103ABC
		// (set) Token: 0x06003098 RID: 12440 RVA: 0x001058E4 File Offset: 0x00103AE4
		public unsafe float field_Private_Single_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_4)) = value;
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06003099 RID: 12441 RVA: 0x00105908 File Offset: 0x00103B08
		// (set) Token: 0x0600309A RID: 12442 RVA: 0x00105930 File Offset: 0x00103B30
		public unsafe float field_Private_Single_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_5)) = value;
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x0600309B RID: 12443 RVA: 0x00105954 File Offset: 0x00103B54
		// (set) Token: 0x0600309C RID: 12444 RVA: 0x0010597C File Offset: 0x00103B7C
		public unsafe float field_Private_Single_6
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_6);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_6)) = value;
			}
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x0600309D RID: 12445 RVA: 0x001059A0 File Offset: 0x00103BA0
		// (set) Token: 0x0600309E RID: 12446 RVA: 0x001059C8 File Offset: 0x00103BC8
		public unsafe bool field_Private_Boolean_6
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_6);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_6)) = value;
			}
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x0600309F RID: 12447 RVA: 0x001059EC File Offset: 0x00103BEC
		// (set) Token: 0x060030A0 RID: 12448 RVA: 0x00105A14 File Offset: 0x00103C14
		public unsafe int field_Private_Int32_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_4)) = value;
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x060030A1 RID: 12449 RVA: 0x00105A38 File Offset: 0x00103C38
		// (set) Token: 0x060030A2 RID: 12450 RVA: 0x00105A60 File Offset: 0x00103C60
		public unsafe int field_Private_Int32_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_5)) = value;
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x060030A3 RID: 12451 RVA: 0x00105A84 File Offset: 0x00103C84
		// (set) Token: 0x060030A4 RID: 12452 RVA: 0x00105AAC File Offset: 0x00103CAC
		public unsafe bool field_Private_Boolean_7
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_7);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_7)) = value;
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x060030A5 RID: 12453 RVA: 0x00105AD0 File Offset: 0x00103CD0
		// (set) Token: 0x060030A6 RID: 12454 RVA: 0x00105AF8 File Offset: 0x00103CF8
		public unsafe bool field_Private_Boolean_8
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_8);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_8)) = value;
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x060030A7 RID: 12455 RVA: 0x00105B1C File Offset: 0x00103D1C
		// (set) Token: 0x060030A8 RID: 12456 RVA: 0x00105B44 File Offset: 0x00103D44
		public unsafe EnhancedScroller.EnumNPublicSealedvaOnAlNe4vUnique field_Private_EnumNPublicSealedvaOnAlNe4vUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_EnumNPublicSealedvaOnAlNe4vUnique_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_EnumNPublicSealedvaOnAlNe4vUnique_0)) = value;
			}
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x060030A9 RID: 12457 RVA: 0x00105B68 File Offset: 0x00103D68
		// (set) Token: 0x060030AA RID: 12458 RVA: 0x00105B90 File Offset: 0x00103D90
		public unsafe float field_Private_Single_7
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_7);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_7)) = value;
			}
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x060030AB RID: 12459 RVA: 0x00105BB4 File Offset: 0x00103DB4
		// (set) Token: 0x060030AC RID: 12460 RVA: 0x00105BDC File Offset: 0x00103DDC
		public unsafe bool field_Private_Boolean_9
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_9);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_9)) = value;
			}
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x060030AD RID: 12461 RVA: 0x00105C00 File Offset: 0x00103E00
		// (set) Token: 0x060030AE RID: 12462 RVA: 0x00105C28 File Offset: 0x00103E28
		public unsafe bool field_Private_Boolean_10
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_10);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_10)) = value;
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x060030AF RID: 12463 RVA: 0x00105C4C File Offset: 0x00103E4C
		// (set) Token: 0x060030B0 RID: 12464 RVA: 0x00105C74 File Offset: 0x00103E74
		public unsafe bool field_Private_Boolean_11
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_11);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Boolean_11)) = value;
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x060030B1 RID: 12465 RVA: 0x00105C98 File Offset: 0x00103E98
		// (set) Token: 0x060030B2 RID: 12466 RVA: 0x00105CC0 File Offset: 0x00103EC0
		public unsafe int field_Private_Int32_6
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_6);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Int32_6)) = value;
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x060030B3 RID: 12467 RVA: 0x00105CE4 File Offset: 0x00103EE4
		// (set) Token: 0x060030B4 RID: 12468 RVA: 0x00105D0C File Offset: 0x00103F0C
		public unsafe float field_Private_Single_8
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_8);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.NativeFieldInfoPtr_field_Private_Single_8)) = value;
			}
		}

		// Token: 0x0400266D RID: 9837
		private static readonly IntPtr NativeFieldInfoPtr_scrollDirection;

		// Token: 0x0400266E RID: 9838
		private static readonly IntPtr NativeFieldInfoPtr_spacing;

		// Token: 0x0400266F RID: 9839
		private static readonly IntPtr NativeFieldInfoPtr_padding;

		// Token: 0x04002670 RID: 9840
		private static readonly IntPtr NativeFieldInfoPtr_loop;

		// Token: 0x04002671 RID: 9841
		private static readonly IntPtr NativeFieldInfoPtr_loopWhileDragging;

		// Token: 0x04002672 RID: 9842
		private static readonly IntPtr NativeFieldInfoPtr_maxVelocity;

		// Token: 0x04002673 RID: 9843
		private static readonly IntPtr NativeFieldInfoPtr_scrollbarVisibility;

		// Token: 0x04002674 RID: 9844
		private static readonly IntPtr NativeFieldInfoPtr_snapping;

		// Token: 0x04002675 RID: 9845
		private static readonly IntPtr NativeFieldInfoPtr_snapVelocityThreshold;

		// Token: 0x04002676 RID: 9846
		private static readonly IntPtr NativeFieldInfoPtr_snapWatchOffset;

		// Token: 0x04002677 RID: 9847
		private static readonly IntPtr NativeFieldInfoPtr_snapJumpToOffset;

		// Token: 0x04002678 RID: 9848
		private static readonly IntPtr NativeFieldInfoPtr_snapCellCenterOffset;

		// Token: 0x04002679 RID: 9849
		private static readonly IntPtr NativeFieldInfoPtr_snapUseCellSpacing;

		// Token: 0x0400267A RID: 9850
		private static readonly IntPtr NativeFieldInfoPtr_snapTweenType;

		// Token: 0x0400267B RID: 9851
		private static readonly IntPtr NativeFieldInfoPtr_snapTweenTime;

		// Token: 0x0400267C RID: 9852
		private static readonly IntPtr NativeFieldInfoPtr_snapWhileDragging;

		// Token: 0x0400267D RID: 9853
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

		// Token: 0x0400267E RID: 9854
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

		// Token: 0x0400267F RID: 9855
		private static readonly IntPtr NativeFieldInfoPtr_cellViewVisibilityChanged;

		// Token: 0x04002680 RID: 9856
		private static readonly IntPtr NativeFieldInfoPtr_cellViewWillRecycle;

		// Token: 0x04002681 RID: 9857
		private static readonly IntPtr NativeFieldInfoPtr_scrollerScrolled;

		// Token: 0x04002682 RID: 9858
		private static readonly IntPtr NativeFieldInfoPtr_scrollerSnapped;

		// Token: 0x04002683 RID: 9859
		private static readonly IntPtr NativeFieldInfoPtr_scrollerScrollingChanged;

		// Token: 0x04002684 RID: 9860
		private static readonly IntPtr NativeFieldInfoPtr_scrollerTweeningChanged;

		// Token: 0x04002685 RID: 9861
		private static readonly IntPtr NativeFieldInfoPtr_cellViewInstantiated;

		// Token: 0x04002686 RID: 9862
		private static readonly IntPtr NativeFieldInfoPtr_cellViewReused;

		// Token: 0x04002687 RID: 9863
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04002688 RID: 9864
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04002689 RID: 9865
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x0400268A RID: 9866
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

		// Token: 0x0400268B RID: 9867
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ScrollRect_0;

		// Token: 0x0400268C RID: 9868
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RectTransform_0;

		// Token: 0x0400268D RID: 9869
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Scrollbar_0;

		// Token: 0x0400268E RID: 9870
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RectTransform_1;

		// Token: 0x0400268F RID: 9871
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_HorizontalOrVerticalLayoutGroup_0;

		// Token: 0x04002690 RID: 9872
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0;

		// Token: 0x04002691 RID: 9873
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_4;

		// Token: 0x04002692 RID: 9874
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_5;

		// Token: 0x04002693 RID: 9875
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_EnhancedScrollerCellView_0;

		// Token: 0x04002694 RID: 9876
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_LayoutElement_0;

		// Token: 0x04002695 RID: 9877
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_LayoutElement_1;

		// Token: 0x04002696 RID: 9878
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RectTransform_2;

		// Token: 0x04002697 RID: 9879
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_Single_0;

		// Token: 0x04002698 RID: 9880
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_Single_1;

		// Token: 0x04002699 RID: 9881
		private static readonly IntPtr NativeFieldInfoPtr__scrollPosition;

		// Token: 0x0400269A RID: 9882
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ObjectPublicTBIInLHGPTUnique_1_EnhancedScrollerCellView_1;

		// Token: 0x0400269B RID: 9883
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400269C RID: 9884
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x0400269D RID: 9885
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

		// Token: 0x0400269E RID: 9886
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

		// Token: 0x0400269F RID: 9887
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_2;

		// Token: 0x040026A0 RID: 9888
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_3;

		// Token: 0x040026A1 RID: 9889
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_4;

		// Token: 0x040026A2 RID: 9890
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_5;

		// Token: 0x040026A3 RID: 9891
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_6;

		// Token: 0x040026A4 RID: 9892
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_6;

		// Token: 0x040026A5 RID: 9893
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_4;

		// Token: 0x040026A6 RID: 9894
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_5;

		// Token: 0x040026A7 RID: 9895
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_7;

		// Token: 0x040026A8 RID: 9896
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_8;

		// Token: 0x040026A9 RID: 9897
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EnumNPublicSealedvaOnAlNe4vUnique_0;

		// Token: 0x040026AA RID: 9898
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_7;

		// Token: 0x040026AB RID: 9899
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_9;

		// Token: 0x040026AC RID: 9900
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_10;

		// Token: 0x040026AD RID: 9901
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_11;

		// Token: 0x040026AE RID: 9902
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_6;

		// Token: 0x040026AF RID: 9903
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_8;

		// Token: 0x040026B0 RID: 9904
		private static readonly IntPtr NativeMethodInfoPtr_GetCellViewIndexAtPosition_Public_Int32_Single_0;

		// Token: 0x040026B1 RID: 9905
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_0;

		// Token: 0x040026B2 RID: 9906
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Boolean_PDM_0;

		// Token: 0x040026B3 RID: 9907
		private static readonly IntPtr NativeMethodInfoPtr_set_Loop_Public_set_Void_Boolean_0;

		// Token: 0x040026B4 RID: 9908
		private static readonly IntPtr NativeMethodInfoPtr_GetScrollPositionForDataIndex_Public_Single_Int32_EnumNPublicSealedvaBeAf3vUnique_0;

		// Token: 0x040026B5 RID: 9909
		private static readonly IntPtr NativeMethodInfoPtr_get_ScrollRect_Public_get_ScrollRect_0;

		// Token: 0x040026B6 RID: 9910
		private static readonly IntPtr NativeMethodInfoPtr_set_lookAheadAfter_Public_set_Void_Single_0;

		// Token: 0x040026B7 RID: 9911
		private static readonly IntPtr NativeMethodInfoPtr_GetCellViewAtDataIndex_Public_EnhancedScrollerCellView_Int32_0;

		// Token: 0x040026B8 RID: 9912
		private static readonly IntPtr NativeMethodInfoPtr_get_StartCellViewIndex_Public_get_Int32_0;

		// Token: 0x040026B9 RID: 9913
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_0;

		// Token: 0x040026BA RID: 9914
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Int32_0;

		// Token: 0x040026BB RID: 9915
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_0;

		// Token: 0x040026BC RID: 9916
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_EnumNPublicSealedvaimlispea34eaeaeaeaUnique_Single_Single_Single_Action_PDM_0;

		// Token: 0x040026BD RID: 9917
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_3;

		// Token: 0x040026BE RID: 9918
		private static readonly IntPtr NativeMethodInfoPtr_OnEndDrag_Public_Virtual_Final_New_Void_PointerEventData_1;

		// Token: 0x040026BF RID: 9919
		private static readonly IntPtr NativeMethodInfoPtr_get_ScrollPosition_Public_get_Single_0;

		// Token: 0x040026C0 RID: 9920
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Boolean_0;

		// Token: 0x040026C1 RID: 9921
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_1;

		// Token: 0x040026C2 RID: 9922
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_2;

		// Token: 0x040026C3 RID: 9923
		private static readonly IntPtr NativeMethodInfoPtr_get_ScrollRectSize_Public_get_Single_0;

		// Token: 0x040026C4 RID: 9924
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_Single_PDM_0;

		// Token: 0x040026C5 RID: 9925
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_IEnumerator_EnumNPublicSealedvaimlispea34eaeaeaeaUnique_Single_Single_Single_Action_PDM_1;

		// Token: 0x040026C6 RID: 9926
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_3;

		// Token: 0x040026C7 RID: 9927
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_0;

		// Token: 0x040026C8 RID: 9928
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_4;

		// Token: 0x040026C9 RID: 9929
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_5;

		// Token: 0x040026CA RID: 9930
		private static readonly IntPtr NativeMethodInfoPtr_IgnoreLoopJump_Public_Void_Boolean_0;

		// Token: 0x040026CB RID: 9931
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_1;

		// Token: 0x040026CC RID: 9932
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_1;

		// Token: 0x040026CD RID: 9933
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_EnhancedScrollerCellView_0;

		// Token: 0x040026CE RID: 9934
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_6;

		// Token: 0x040026CF RID: 9935
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_7;

		// Token: 0x040026D0 RID: 9936
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Int32_Single_Int32_Int32_PDM_0;

		// Token: 0x040026D1 RID: 9937
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_2;

		// Token: 0x040026D2 RID: 9938
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Single_0;

		// Token: 0x040026D3 RID: 9939
		private static readonly IntPtr NativeMethodInfoPtr_ClearRecycled_Public_Void_0;

		// Token: 0x040026D4 RID: 9940
		private static readonly IntPtr NativeMethodInfoPtr_get_FirstPadder_Public_get_LayoutElement_0;

		// Token: 0x040026D5 RID: 9941
		private static readonly IntPtr NativeMethodInfoPtr_SetScrollPositionImmediately_Public_Void_Single_0;

		// Token: 0x040026D6 RID: 9942
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_8;

		// Token: 0x040026D7 RID: 9943
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_RectTransform_0;

		// Token: 0x040026D8 RID: 9944
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_9;

		// Token: 0x040026D9 RID: 9945
		private static readonly IntPtr NativeMethodInfoPtr_get_Loop_Public_get_Boolean_0;

		// Token: 0x040026DA RID: 9946
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_Int32_0;

		// Token: 0x040026DB RID: 9947
		private static readonly IntPtr NativeMethodInfoPtr_get_lookAheadAfter_Public_get_Single_0;

		// Token: 0x040026DC RID: 9948
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_10;

		// Token: 0x040026DD RID: 9949
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_PDM_0;

		// Token: 0x040026DE RID: 9950
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Boolean_PDM_0;

		// Token: 0x040026DF RID: 9951
		private static readonly IntPtr NativeMethodInfoPtr_get_lookAheadBefore_Public_get_Single_0;

		// Token: 0x040026E0 RID: 9952
		private static readonly IntPtr NativeMethodInfoPtr_set_lookAheadBefore_Public_set_Void_Single_0;

		// Token: 0x040026E1 RID: 9953
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_3;

		// Token: 0x040026E2 RID: 9954
		private static readonly IntPtr NativeMethodInfoPtr_get_Delegate_Public_get_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0;

		// Token: 0x040026E3 RID: 9955
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_LayoutElement_0;

		// Token: 0x040026E4 RID: 9956
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_EnhancedScrollerCellView_EnhancedScrollerCellView_PDM_0;

		// Token: 0x040026E5 RID: 9957
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_11;

		// Token: 0x040026E6 RID: 9958
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Vector2_PDM_0;

		// Token: 0x040026E7 RID: 9959
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_12;

		// Token: 0x040026E8 RID: 9960
		private static readonly IntPtr NativeMethodInfoPtr_OnBeginDrag_Public_Virtual_Final_New_Void_PointerEventData_1;

		// Token: 0x040026E9 RID: 9961
		private static readonly IntPtr NativeMethodInfoPtr_get_NormalizedScrollPosition_Public_get_Single_0;

		// Token: 0x040026EA RID: 9962
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_13;

		// Token: 0x040026EB RID: 9963
		private static readonly IntPtr NativeMethodInfoPtr_get_IsScrolling_Public_get_Boolean_0;

		// Token: 0x040026EC RID: 9964
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_set_Void_Boolean_0;

		// Token: 0x040026ED RID: 9965
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_14;

		// Token: 0x040026EE RID: 9966
		private static readonly IntPtr NativeMethodInfoPtr_set_LinearVelocity_Public_set_Void_Single_0;

		// Token: 0x040026EF RID: 9967
		private static readonly IntPtr NativeMethodInfoPtr_set_Velocity_Public_set_Void_Vector2_0;

		// Token: 0x040026F0 RID: 9968
		private static readonly IntPtr NativeMethodInfoPtr_ClearActive_Public_Void_0;

		// Token: 0x040026F1 RID: 9969
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_15;

		// Token: 0x040026F2 RID: 9970
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_16;

		// Token: 0x040026F3 RID: 9971
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_17;

		// Token: 0x040026F4 RID: 9972
		private static readonly IntPtr NativeMethodInfoPtr_get_EndDataIndex_Public_get_Int32_0;

		// Token: 0x040026F5 RID: 9973
		private static readonly IntPtr NativeMethodInfoPtr_get_LastPadder_Public_get_LayoutElement_0;

		// Token: 0x040026F6 RID: 9974
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_18;

		// Token: 0x040026F7 RID: 9975
		private static readonly IntPtr NativeMethodInfoPtr_GetCellView_Public_EnhancedScrollerCellView_EnhancedScrollerCellView_0;

		// Token: 0x040026F8 RID: 9976
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_0;

		// Token: 0x040026F9 RID: 9977
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_2;

		// Token: 0x040026FA RID: 9978
		private static readonly IntPtr NativeMethodInfoPtr_JumpToDataIndex_Public_Void_Int32_Single_Single_Boolean_EnumNPublicSealedvaimlispea34eaeaeaeaUnique_Single_Action_EnumNPublicSealedvaClUpDo4vUnique_0;

		// Token: 0x040026FB RID: 9979
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Single_0;

		// Token: 0x040026FC RID: 9980
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_19;

		// Token: 0x040026FD RID: 9981
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_20;

		// Token: 0x040026FE RID: 9982
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_3;

		// Token: 0x040026FF RID: 9983
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_4;

		// Token: 0x04002700 RID: 9984
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Single_Single_Single_Single_PDM_0;

		// Token: 0x04002701 RID: 9985
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_21;

		// Token: 0x04002702 RID: 9986
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_22;

		// Token: 0x04002703 RID: 9987
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_23;

		// Token: 0x04002704 RID: 9988
		private static readonly IntPtr NativeMethodInfoPtr_get_NumberOfCells_Public_get_Int32_0;

		// Token: 0x04002705 RID: 9989
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_3;

		// Token: 0x04002706 RID: 9990
		private static readonly IntPtr NativeMethodInfoPtr_get_Velocity_Public_get_Vector2_0;

		// Token: 0x04002707 RID: 9991
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_24;

		// Token: 0x04002708 RID: 9992
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_25;

		// Token: 0x04002709 RID: 9993
		private static readonly IntPtr NativeMethodInfoPtr_GetScrollPositionForCellViewIndex_Public_Single_Int32_EnumNPublicSealedvaBeAf3vUnique_0;

		// Token: 0x0400270A RID: 9994
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_26;

		// Token: 0x0400270B RID: 9995
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_EnumNPrivateSealedvaFiLa3vUnique_PDM_0;

		// Token: 0x0400270C RID: 9996
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_byref_Int32_byref_Int32_0;

		// Token: 0x0400270D RID: 9997
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_27;

		// Token: 0x0400270E RID: 9998
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_3;

		// Token: 0x0400270F RID: 9999
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_28;

		// Token: 0x04002710 RID: 10000
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Int32_EnumNPrivateSealedvaFiLa3vUnique_0;

		// Token: 0x04002711 RID: 10001
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Void_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0;

		// Token: 0x04002712 RID: 10002
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_29;

		// Token: 0x04002713 RID: 10003
		private static readonly IntPtr NativeMethodInfoPtr_ClearAll_Public_Void_0;

		// Token: 0x04002714 RID: 10004
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Single_PDM_0;

		// Token: 0x04002715 RID: 10005
		private static readonly IntPtr NativeMethodInfoPtr_ToggleLoop_Public_Void_0;

		// Token: 0x04002716 RID: 10006
		private static readonly IntPtr NativeMethodInfoPtr_get_Container_Public_get_RectTransform_0;

		// Token: 0x04002717 RID: 10007
		private static readonly IntPtr NativeMethodInfoPtr_get_ScrollSize_Public_get_Single_0;

		// Token: 0x04002718 RID: 10008
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_30;

		// Token: 0x04002719 RID: 10009
		private static readonly IntPtr NativeMethodInfoPtr_get_EndCellViewIndex_Public_get_Int32_0;

		// Token: 0x0400271A RID: 10010
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_31;

		// Token: 0x0400271B RID: 10011
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_32;

		// Token: 0x0400271C RID: 10012
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_33;

		// Token: 0x0400271D RID: 10013
		private static readonly IntPtr NativeMethodInfoPtr_ReloadData_Public_Void_Single_0;

		// Token: 0x0400271E RID: 10014
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_3;

		// Token: 0x0400271F RID: 10015
		private static readonly IntPtr NativeMethodInfoPtr_Snap_Public_Void_0;

		// Token: 0x04002720 RID: 10016
		private static readonly IntPtr NativeMethodInfoPtr_RefreshActiveCellViews_Public_Void_0;

		// Token: 0x04002721 RID: 10017
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_3;

		// Token: 0x04002722 RID: 10018
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_34;

		// Token: 0x04002723 RID: 10019
		private static readonly IntPtr NativeMethodInfoPtr_get_LinearVelocity_Public_get_Single_0;

		// Token: 0x04002724 RID: 10020
		private static readonly IntPtr NativeMethodInfoPtr_get_ScrollbarVisibility_Public_get_EnumNPublicSealedvaOnAlNe4vUnique_0;

		// Token: 0x04002725 RID: 10021
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Int32_Single_Int32_Int32_0;

		// Token: 0x04002726 RID: 10022
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_35;

		// Token: 0x04002727 RID: 10023
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_5;

		// Token: 0x04002728 RID: 10024
		private static readonly IntPtr NativeMethodInfoPtr_set_ScrollPosition_Public_set_Void_Single_0;

		// Token: 0x04002729 RID: 10025
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_36;

		// Token: 0x0400272A RID: 10026
		private static readonly IntPtr NativeMethodInfoPtr_set_ScrollbarVisibility_Public_set_Void_EnumNPublicSealedvaOnAlNe4vUnique_0;

		// Token: 0x0400272B RID: 10027
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_EnhancedScrollerCellView_Int32_PDM_0;

		// Token: 0x0400272C RID: 10028
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x0400272D RID: 10029
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_1;

		// Token: 0x0400272E RID: 10030
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_EnumNPublicSealedvaOnAlNe4vUnique_0;

		// Token: 0x0400272F RID: 10031
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_37;

		// Token: 0x04002730 RID: 10032
		private static readonly IntPtr NativeMethodInfoPtr_get_StartDataIndex_Public_get_Int32_0;

		// Token: 0x04002731 RID: 10033
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_38;

		// Token: 0x04002732 RID: 10034
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_39;

		// Token: 0x04002733 RID: 10035
		private static readonly IntPtr NativeMethodInfoPtr_set_Delegate_Public_set_Void_InterfacePublicAbstractGeInIPEnSiGeANIPEnCAUnique_0;

		// Token: 0x04002734 RID: 10036
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_40;

		// Token: 0x04002735 RID: 10037
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_41;

		// Token: 0x04002736 RID: 10038
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002737 RID: 10039
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Static_Single_Single_Single_Single_PDM_42;

		// Token: 0x04002738 RID: 10040
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_PDM_6;

		// Token: 0x04002739 RID: 10041
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Boolean_2;

		// Token: 0x0400273A RID: 10042
		private static readonly IntPtr NativeMethodInfoPtr_get_IsTweening_Public_get_Boolean_0;

		// Token: 0x02000106 RID: 262
		[ObfuscatedName("EnhancedUI.EnhancedScroller.EnhancedScroller/LOLKMNACBMP")]
		public enum EnumNPublicSealedvaVeHo3vUnique
		{
			// Token: 0x0400273C RID: 10044
			Vertical,
			// Token: 0x0400273D RID: 10045
			Horizontal
		}

		// Token: 0x02000107 RID: 263
		[ObfuscatedName("EnhancedUI.EnhancedScroller.EnhancedScroller/IAPFIPILPIF")]
		public enum EnumNPublicSealedvaBeAf3vUnique
		{
			// Token: 0x0400273F RID: 10047
			Before,
			// Token: 0x04002740 RID: 10048
			After
		}

		// Token: 0x02000108 RID: 264
		[ObfuscatedName("EnhancedUI.EnhancedScroller.EnhancedScroller/LOFHGFNLPHH")]
		public enum EnumNPublicSealedvaOnAlNe4vUnique
		{
			// Token: 0x04002742 RID: 10050
			OnlyIfNeeded,
			// Token: 0x04002743 RID: 10051
			Always,
			// Token: 0x04002744 RID: 10052
			Never
		}

		// Token: 0x02000109 RID: 265
		[ObfuscatedName("EnhancedUI.EnhancedScroller.EnhancedScroller/LABGHCNAEPL")]
		public enum EnumNPublicSealedvaClUpDo4vUnique
		{
			// Token: 0x04002746 RID: 10054
			Closest,
			// Token: 0x04002747 RID: 10055
			Up,
			// Token: 0x04002748 RID: 10056
			Down
		}

		// Token: 0x0200010A RID: 266
		[ObfuscatedName("EnhancedUI.EnhancedScroller.EnhancedScroller/MOMDFOGOHPI")]
		public enum EnumNPrivateSealedvaFiLa3vUnique
		{
			// Token: 0x0400274A RID: 10058
			First,
			// Token: 0x0400274B RID: 10059
			Last
		}

		// Token: 0x0200010B RID: 267
		[ObfuscatedName("EnhancedUI.EnhancedScroller.EnhancedScroller/OFOCCNGBKLI")]
		public enum EnumNPublicSealedvaimlispea34eaeaeaeaUnique
		{
			// Token: 0x0400274D RID: 10061
			immediate,
			// Token: 0x0400274E RID: 10062
			linear,
			// Token: 0x0400274F RID: 10063
			spring,
			// Token: 0x04002750 RID: 10064
			easeInQuad,
			// Token: 0x04002751 RID: 10065
			easeOutQuad,
			// Token: 0x04002752 RID: 10066
			easeInOutQuad,
			// Token: 0x04002753 RID: 10067
			easeInCubic,
			// Token: 0x04002754 RID: 10068
			easeOutCubic,
			// Token: 0x04002755 RID: 10069
			easeInOutCubic,
			// Token: 0x04002756 RID: 10070
			easeInQuart,
			// Token: 0x04002757 RID: 10071
			easeOutQuart,
			// Token: 0x04002758 RID: 10072
			easeInOutQuart,
			// Token: 0x04002759 RID: 10073
			easeInQuint,
			// Token: 0x0400275A RID: 10074
			easeOutQuint,
			// Token: 0x0400275B RID: 10075
			easeInOutQuint,
			// Token: 0x0400275C RID: 10076
			easeInSine,
			// Token: 0x0400275D RID: 10077
			easeOutSine,
			// Token: 0x0400275E RID: 10078
			easeInOutSine,
			// Token: 0x0400275F RID: 10079
			easeInExpo,
			// Token: 0x04002760 RID: 10080
			easeOutExpo,
			// Token: 0x04002761 RID: 10081
			easeInOutExpo,
			// Token: 0x04002762 RID: 10082
			easeInCirc,
			// Token: 0x04002763 RID: 10083
			easeOutCirc,
			// Token: 0x04002764 RID: 10084
			easeInOutCirc,
			// Token: 0x04002765 RID: 10085
			easeInBounce,
			// Token: 0x04002766 RID: 10086
			easeOutBounce,
			// Token: 0x04002767 RID: 10087
			easeInOutBounce,
			// Token: 0x04002768 RID: 10088
			easeInBack,
			// Token: 0x04002769 RID: 10089
			easeOutBack,
			// Token: 0x0400276A RID: 10090
			easeInOutBack,
			// Token: 0x0400276B RID: 10091
			easeInElastic,
			// Token: 0x0400276C RID: 10092
			easeOutElastic,
			// Token: 0x0400276D RID: 10093
			easeInOutElastic
		}

		// Token: 0x0200010C RID: 268
		[ObfuscatedName("EnhancedUI.EnhancedScroller.EnhancedScroller/EADGINIAHND")]
		public sealed class ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique : global::Il2CppSystem.Object
		{
			// Token: 0x060030B5 RID: 12469 RVA: 0x00105D30 File Offset: 0x00103F30
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060030B6 RID: 12470 RVA: 0x00105D90 File Offset: 0x00103F90
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060030B7 RID: 12471 RVA: 0x00105DD4 File Offset: 0x00103FD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123140, XrefRangeEnd = 123144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170009AC RID: 2476
			// (get) Token: 0x060030B8 RID: 12472 RVA: 0x00105E24 File Offset: 0x00104024
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060030B9 RID: 12473 RVA: 0x00105E7C File Offset: 0x0010407C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 123144, XrefRangeEnd = 123150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170009AD RID: 2477
			// (get) Token: 0x060030BA RID: 12474 RVA: 0x00105EC0 File Offset: 0x001040C0
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060030BB RID: 12475 RVA: 0x00105F18 File Offset: 0x00104118
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique()
			{
				Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EnhancedScroller>.NativeClassPtr, "EADGINIAHND");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr);
				EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr, "<>1__state");
				EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr, "<>2__current");
				EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_tweenType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr, "tweenType");
				EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr, "time");
				EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_field_Public_EnhancedScroller_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr, "<>4__this");
				EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr, "start");
				EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_end = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr, "end");
				EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_tweenComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr, "tweenComplete");
				EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr__newPosition_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr, "<newPosition>5__2");
				EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr, 100670980);
				EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr, 100670981);
				EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr, 100670982);
				EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr, 100670983);
				EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr, 100670984);
				EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique>.NativeClassPtr, 100670985);
			}

			// Token: 0x060030BC RID: 12476 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170009A3 RID: 2467
			// (get) Token: 0x060030BD RID: 12477 RVA: 0x00106070 File Offset: 0x00104270
			// (set) Token: 0x060030BE RID: 12478 RVA: 0x00106098 File Offset: 0x00104298
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170009A4 RID: 2468
			// (get) Token: 0x060030BF RID: 12479 RVA: 0x001060BC File Offset: 0x001042BC
			// (set) Token: 0x060030C0 RID: 12480 RVA: 0x001060F0 File Offset: 0x001042F0
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009A5 RID: 2469
			// (get) Token: 0x060030C1 RID: 12481 RVA: 0x00106118 File Offset: 0x00104318
			// (set) Token: 0x060030C2 RID: 12482 RVA: 0x00106140 File Offset: 0x00104340
			public unsafe EnhancedScroller.EnumNPublicSealedvaimlispea34eaeaeaeaUnique tweenType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_tweenType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_tweenType)) = value;
				}
			}

			// Token: 0x170009A6 RID: 2470
			// (get) Token: 0x060030C3 RID: 12483 RVA: 0x00106164 File Offset: 0x00104364
			// (set) Token: 0x060030C4 RID: 12484 RVA: 0x0010618C File Offset: 0x0010438C
			public unsafe float time
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_time);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_time)) = value;
				}
			}

			// Token: 0x170009A7 RID: 2471
			// (get) Token: 0x060030C5 RID: 12485 RVA: 0x001061B0 File Offset: 0x001043B0
			// (set) Token: 0x060030C6 RID: 12486 RVA: 0x001061E4 File Offset: 0x001043E4
			public unsafe EnhancedScroller field_Public_EnhancedScroller_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_field_Public_EnhancedScroller_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnhancedScroller>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_field_Public_EnhancedScroller_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009A8 RID: 2472
			// (get) Token: 0x060030C7 RID: 12487 RVA: 0x0010620C File Offset: 0x0010440C
			// (set) Token: 0x060030C8 RID: 12488 RVA: 0x00106234 File Offset: 0x00104434
			public unsafe float start
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_start);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_start)) = value;
				}
			}

			// Token: 0x170009A9 RID: 2473
			// (get) Token: 0x060030C9 RID: 12489 RVA: 0x00106258 File Offset: 0x00104458
			// (set) Token: 0x060030CA RID: 12490 RVA: 0x00106280 File Offset: 0x00104480
			public unsafe float end
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_end);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_end)) = value;
				}
			}

			// Token: 0x170009AA RID: 2474
			// (get) Token: 0x060030CB RID: 12491 RVA: 0x001062A4 File Offset: 0x001044A4
			// (set) Token: 0x060030CC RID: 12492 RVA: 0x001062D8 File Offset: 0x001044D8
			public unsafe Action tweenComplete
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_tweenComplete);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr_tweenComplete), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009AB RID: 2475
			// (get) Token: 0x060030CD RID: 12493 RVA: 0x00106300 File Offset: 0x00104500
			// (set) Token: 0x060030CE RID: 12494 RVA: 0x00106328 File Offset: 0x00104528
			public unsafe float _newPosition_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr__newPosition_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnhancedScroller.ObjectNPrivateSealedIEnumerator1ObjectIEnumeratorIDisposableInObtwObSitiEnstSienUnique.NativeFieldInfoPtr__newPosition_5__2)) = value;
				}
			}

			// Token: 0x0400276E RID: 10094
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400276F RID: 10095
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04002770 RID: 10096
			private static readonly IntPtr NativeFieldInfoPtr_tweenType;

			// Token: 0x04002771 RID: 10097
			private static readonly IntPtr NativeFieldInfoPtr_time;

			// Token: 0x04002772 RID: 10098
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_EnhancedScroller_0;

			// Token: 0x04002773 RID: 10099
			private static readonly IntPtr NativeFieldInfoPtr_start;

			// Token: 0x04002774 RID: 10100
			private static readonly IntPtr NativeFieldInfoPtr_end;

			// Token: 0x04002775 RID: 10101
			private static readonly IntPtr NativeFieldInfoPtr_tweenComplete;

			// Token: 0x04002776 RID: 10102
			private static readonly IntPtr NativeFieldInfoPtr__newPosition_5__2;

			// Token: 0x04002777 RID: 10103
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04002778 RID: 10104
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04002779 RID: 10105
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400277A RID: 10106
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400277B RID: 10107
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400277C RID: 10108
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
