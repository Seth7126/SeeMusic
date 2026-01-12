using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AdvancedColorPicker
{
	// Token: 0x0200040B RID: 1035
	public class WindowDragger : UIBehaviour
	{
		// Token: 0x0600B9ED RID: 47597 RVA: 0x003D9E28 File Offset: 0x003D8028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441771, XrefRangeEnd = 441780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_0(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B9EE RID: 47598 RVA: 0x003D9E84 File Offset: 0x003D8084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441780, XrefRangeEnd = 441801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 Method_Private_Vector2_Vector2_PDM_0(Vector2 param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_Vector2_Vector2_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600B9EF RID: 47599 RVA: 0x003D9EE8 File Offset: 0x003D80E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441801, XrefRangeEnd = 441803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600B9F0 RID: 47600 RVA: 0x003D9F40 File Offset: 0x003D8140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441803, XrefRangeEnd = 441813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_1(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B9F1 RID: 47601 RVA: 0x003D9F9C File Offset: 0x003D819C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441813, XrefRangeEnd = 441815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600B9F2 RID: 47602 RVA: 0x003D9FF4 File Offset: 0x003D81F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441815, XrefRangeEnd = 441817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600B9F3 RID: 47603 RVA: 0x003DA04C File Offset: 0x003D824C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 441838, RefRangeEnd = 441841, XrefRangeStart = 441817, XrefRangeEnd = 441838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 Method_Private_Vector2_Vector2_0(Vector2 param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_Vector2_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600B9F4 RID: 47604 RVA: 0x003DA0B0 File Offset: 0x003D82B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441841, XrefRangeEnd = 441843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600B9F5 RID: 47605 RVA: 0x003DA108 File Offset: 0x003D8308
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnEndDrag(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_OnEndDrag_Public_Virtual_Final_New_Void_PointerEventData_21, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B9F6 RID: 47606 RVA: 0x003DA164 File Offset: 0x003D8364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441843, XrefRangeEnd = 441853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDrag(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_OnDrag_Public_Virtual_Final_New_Void_PointerEventData_21, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B9F7 RID: 47607 RVA: 0x003DA1C0 File Offset: 0x003D83C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441853, XrefRangeEnd = 441863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_2(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B9F8 RID: 47608 RVA: 0x003DA21C File Offset: 0x003D841C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441863, XrefRangeEnd = 441864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WindowDragger()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B9F9 RID: 47609 RVA: 0x003DA268 File Offset: 0x003D8468
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_3(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B9FA RID: 47610 RVA: 0x003DA2C4 File Offset: 0x003D84C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441864, XrefRangeEnd = 441874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_4(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B9FB RID: 47611 RVA: 0x003DA320 File Offset: 0x003D8520
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 441895, RefRangeEnd = 441897, XrefRangeStart = 441874, XrefRangeEnd = 441895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 Method_Private_Vector2_Vector2_1(Vector2 param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_Vector2_Vector2_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600B9FC RID: 47612 RVA: 0x003DA384 File Offset: 0x003D8584
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_5(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B9FD RID: 47613 RVA: 0x003DA3E0 File Offset: 0x003D85E0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_6(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B9FE RID: 47614 RVA: 0x003DA43C File Offset: 0x003D863C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441897, XrefRangeEnd = 441906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_7(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B9FF RID: 47615 RVA: 0x003DA498 File Offset: 0x003D8698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441906, XrefRangeEnd = 441916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_8(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600BA00 RID: 47616 RVA: 0x003DA4F4 File Offset: 0x003D86F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 441937, RefRangeEnd = 441939, XrefRangeStart = 441916, XrefRangeEnd = 441937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 Method_Private_Vector2_Vector2_2(Vector2 param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_Vector2_Vector2_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600BA01 RID: 47617 RVA: 0x003DA558 File Offset: 0x003D8758
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441939, XrefRangeEnd = 441948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_9(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600BA02 RID: 47618 RVA: 0x003DA5B4 File Offset: 0x003D87B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441948, XrefRangeEnd = 441957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_10(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600BA03 RID: 47619 RVA: 0x003DA610 File Offset: 0x003D8810
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_11(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600BA04 RID: 47620 RVA: 0x003DA66C File Offset: 0x003D886C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 441978, RefRangeEnd = 441979, XrefRangeStart = 441957, XrefRangeEnd = 441978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 Method_Private_Vector2_Vector2_3(Vector2 param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_Vector2_Vector2_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600BA05 RID: 47621 RVA: 0x003DA6D0 File Offset: 0x003D88D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441979, XrefRangeEnd = 441981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600BA06 RID: 47622 RVA: 0x003DA728 File Offset: 0x003D8928
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_12(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600BA07 RID: 47623 RVA: 0x003DA784 File Offset: 0x003D8984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441981, XrefRangeEnd = 441990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnBeginDrag(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_OnBeginDrag_Public_Virtual_Final_New_Void_PointerEventData_21, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600BA08 RID: 47624 RVA: 0x003DA7E0 File Offset: 0x003D89E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441990, XrefRangeEnd = 441992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600BA09 RID: 47625 RVA: 0x003DA838 File Offset: 0x003D8A38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 441992, XrefRangeEnd = 442001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_13(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600BA0A RID: 47626 RVA: 0x003DA894 File Offset: 0x003D8A94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442001, XrefRangeEnd = 442011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_14(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600BA0B RID: 47627 RVA: 0x003DA8F0 File Offset: 0x003D8AF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442011, XrefRangeEnd = 442013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600BA0C RID: 47628 RVA: 0x003DA948 File Offset: 0x003D8B48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442013, XrefRangeEnd = 442022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_15(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600BA0D RID: 47629 RVA: 0x003DA9A4 File Offset: 0x003D8BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442022, XrefRangeEnd = 442043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 Method_Private_Vector2_Vector2_PDM_1(Vector2 param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_Vector2_Vector2_PDM_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600BA0E RID: 47630 RVA: 0x003DAA08 File Offset: 0x003D8C08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442043, XrefRangeEnd = 442045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600BA0F RID: 47631 RVA: 0x003DAA60 File Offset: 0x003D8C60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442045, XrefRangeEnd = 442047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectTransform Method_Private_RectTransform_PDM_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
		}

		// Token: 0x0600BA10 RID: 47632 RVA: 0x003DAAB8 File Offset: 0x003D8CB8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_16(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600BA11 RID: 47633 RVA: 0x003DAB14 File Offset: 0x003D8D14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442047, XrefRangeEnd = 442057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_17(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600BA12 RID: 47634 RVA: 0x003DAB70 File Offset: 0x003D8D70
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_18(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_18, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600BA13 RID: 47635 RVA: 0x003DABCC File Offset: 0x003D8DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442057, XrefRangeEnd = 442067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_19(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600BA14 RID: 47636 RVA: 0x003DAC28 File Offset: 0x003D8E28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 442088, RefRangeEnd = 442089, XrefRangeStart = 442067, XrefRangeEnd = 442088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 Method_Private_Vector2_Vector2_4(Vector2 param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_Vector2_Vector2_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600BA15 RID: 47637 RVA: 0x003DAC8C File Offset: 0x003D8E8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442089, XrefRangeEnd = 442099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Method_Public_Virtual_Final_New_Void_PointerEventData_20(PointerEventData param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_20, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17002355 RID: 9045
		// (get) Token: 0x0600BA16 RID: 47638 RVA: 0x003DACE8 File Offset: 0x003D8EE8
		public unsafe RectTransform prop_RectTransform_0
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 442099, XrefRangeEnd = 442101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowDragger.NativeMethodInfoPtr_Method_Private_get_RectTransform_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
			}
		}

		// Token: 0x0600BA17 RID: 47639 RVA: 0x003DAD40 File Offset: 0x003D8F40
		// Note: this type is marked as 'beforefieldinit'.
		static WindowDragger()
		{
			Il2CppClassPointerStore<WindowDragger>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "AdvancedColorPicker", "WindowDragger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr);
			WindowDragger.NativeFieldInfoPtr_windowToDrag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, "windowToDrag");
			WindowDragger.NativeFieldInfoPtr_clampInsideParentRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, "clampInsideParentRect");
			WindowDragger.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, "BBIFAEGBNFL");
			WindowDragger.NativeFieldInfoPtr_field_Private_Vector2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, "EIIMOBOPCKM");
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693044);
			WindowDragger.NativeMethodInfoPtr_Method_Private_Vector2_Vector2_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693045);
			WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693046);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693047);
			WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693048);
			WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693049);
			WindowDragger.NativeMethodInfoPtr_Method_Private_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693050);
			WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693051);
			WindowDragger.NativeMethodInfoPtr_OnEndDrag_Public_Virtual_Final_New_Void_PointerEventData_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693052);
			WindowDragger.NativeMethodInfoPtr_OnDrag_Public_Virtual_Final_New_Void_PointerEventData_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693053);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693054);
			WindowDragger.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693055);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693056);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693057);
			WindowDragger.NativeMethodInfoPtr_Method_Private_Vector2_Vector2_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693058);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693059);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693060);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693061);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693062);
			WindowDragger.NativeMethodInfoPtr_Method_Private_Vector2_Vector2_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693063);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693064);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693065);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693066);
			WindowDragger.NativeMethodInfoPtr_Method_Private_Vector2_Vector2_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693067);
			WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693068);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693069);
			WindowDragger.NativeMethodInfoPtr_OnBeginDrag_Public_Virtual_Final_New_Void_PointerEventData_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693070);
			WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693071);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693072);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693073);
			WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693074);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693075);
			WindowDragger.NativeMethodInfoPtr_Method_Private_Vector2_Vector2_PDM_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693076);
			WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693077);
			WindowDragger.NativeMethodInfoPtr_Method_Private_RectTransform_PDM_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693078);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693079);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693080);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693081);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693082);
			WindowDragger.NativeMethodInfoPtr_Method_Private_Vector2_Vector2_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693083);
			WindowDragger.NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693084);
			WindowDragger.NativeMethodInfoPtr_Method_Private_get_RectTransform_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowDragger>.NativeClassPtr, 100693085);
		}

		// Token: 0x0600BA18 RID: 47640 RVA: 0x000D7E90 File Offset: 0x000D6090
		public WindowDragger(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17002351 RID: 9041
		// (get) Token: 0x0600BA19 RID: 47641 RVA: 0x003DB108 File Offset: 0x003D9308
		// (set) Token: 0x0600BA1A RID: 47642 RVA: 0x003DB13C File Offset: 0x003D933C
		public unsafe RectTransform windowToDrag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowDragger.NativeFieldInfoPtr_windowToDrag);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowDragger.NativeFieldInfoPtr_windowToDrag), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002352 RID: 9042
		// (get) Token: 0x0600BA1B RID: 47643 RVA: 0x003DB164 File Offset: 0x003D9364
		// (set) Token: 0x0600BA1C RID: 47644 RVA: 0x003DB18C File Offset: 0x003D938C
		public unsafe bool clampInsideParentRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowDragger.NativeFieldInfoPtr_clampInsideParentRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowDragger.NativeFieldInfoPtr_clampInsideParentRect)) = value;
			}
		}

		// Token: 0x17002353 RID: 9043
		// (get) Token: 0x0600BA1D RID: 47645 RVA: 0x003DB1B0 File Offset: 0x003D93B0
		// (set) Token: 0x0600BA1E RID: 47646 RVA: 0x003DB1D8 File Offset: 0x003D93D8
		public unsafe Vector2 field_Private_Vector2_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowDragger.NativeFieldInfoPtr_field_Private_Vector2_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowDragger.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
			}
		}

		// Token: 0x17002354 RID: 9044
		// (get) Token: 0x0600BA1F RID: 47647 RVA: 0x003DB1FC File Offset: 0x003D93FC
		// (set) Token: 0x0600BA20 RID: 47648 RVA: 0x003DB224 File Offset: 0x003D9424
		public unsafe Vector2 field_Private_Vector2_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowDragger.NativeFieldInfoPtr_field_Private_Vector2_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowDragger.NativeFieldInfoPtr_field_Private_Vector2_1)) = value;
			}
		}

		// Token: 0x04009733 RID: 38707
		private static readonly IntPtr NativeFieldInfoPtr_windowToDrag;

		// Token: 0x04009734 RID: 38708
		private static readonly IntPtr NativeFieldInfoPtr_clampInsideParentRect;

		// Token: 0x04009735 RID: 38709
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

		// Token: 0x04009736 RID: 38710
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_1;

		// Token: 0x04009737 RID: 38711
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04009738 RID: 38712
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Vector2_Vector2_PDM_0;

		// Token: 0x04009739 RID: 38713
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_0;

		// Token: 0x0400973A RID: 38714
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_1;

		// Token: 0x0400973B RID: 38715
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_1;

		// Token: 0x0400973C RID: 38716
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_2;

		// Token: 0x0400973D RID: 38717
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Vector2_Vector2_0;

		// Token: 0x0400973E RID: 38718
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_3;

		// Token: 0x0400973F RID: 38719
		private static readonly IntPtr NativeMethodInfoPtr_OnEndDrag_Public_Virtual_Final_New_Void_PointerEventData_21;

		// Token: 0x04009740 RID: 38720
		private static readonly IntPtr NativeMethodInfoPtr_OnDrag_Public_Virtual_Final_New_Void_PointerEventData_21;

		// Token: 0x04009741 RID: 38721
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_2;

		// Token: 0x04009742 RID: 38722
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009743 RID: 38723
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_3;

		// Token: 0x04009744 RID: 38724
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_4;

		// Token: 0x04009745 RID: 38725
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Vector2_Vector2_1;

		// Token: 0x04009746 RID: 38726
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_5;

		// Token: 0x04009747 RID: 38727
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_6;

		// Token: 0x04009748 RID: 38728
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_7;

		// Token: 0x04009749 RID: 38729
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_8;

		// Token: 0x0400974A RID: 38730
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Vector2_Vector2_2;

		// Token: 0x0400974B RID: 38731
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_9;

		// Token: 0x0400974C RID: 38732
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_10;

		// Token: 0x0400974D RID: 38733
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_11;

		// Token: 0x0400974E RID: 38734
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Vector2_Vector2_3;

		// Token: 0x0400974F RID: 38735
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_4;

		// Token: 0x04009750 RID: 38736
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_12;

		// Token: 0x04009751 RID: 38737
		private static readonly IntPtr NativeMethodInfoPtr_OnBeginDrag_Public_Virtual_Final_New_Void_PointerEventData_21;

		// Token: 0x04009752 RID: 38738
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_5;

		// Token: 0x04009753 RID: 38739
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_13;

		// Token: 0x04009754 RID: 38740
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_14;

		// Token: 0x04009755 RID: 38741
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_6;

		// Token: 0x04009756 RID: 38742
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_15;

		// Token: 0x04009757 RID: 38743
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Vector2_Vector2_PDM_1;

		// Token: 0x04009758 RID: 38744
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_7;

		// Token: 0x04009759 RID: 38745
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_RectTransform_PDM_8;

		// Token: 0x0400975A RID: 38746
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_16;

		// Token: 0x0400975B RID: 38747
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_17;

		// Token: 0x0400975C RID: 38748
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_18;

		// Token: 0x0400975D RID: 38749
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_19;

		// Token: 0x0400975E RID: 38750
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Vector2_Vector2_4;

		// Token: 0x0400975F RID: 38751
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Virtual_Final_New_Void_PointerEventData_20;

		// Token: 0x04009760 RID: 38752
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_get_RectTransform_PDM_0;
	}
}
