using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001F3 RID: 499
	public class GeometryChangedEvent : EventBase<GeometryChangedEvent>
	{
		// Token: 0x06001A19 RID: 6681 RVA: 0x0007C080 File Offset: 0x0007A280
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 650263, RefRangeEnd = 650264, XrefRangeStart = 650257, XrefRangeEnd = 650263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GeometryChangedEvent GetPooled(Rect oldRect, Rect newRect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref oldRect;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeometryChangedEvent.NativeMethodInfoPtr_GetPooled_Public_Static_GeometryChangedEvent_Rect_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GeometryChangedEvent>(intPtr3) : null;
		}

		// Token: 0x06001A1A RID: 6682 RVA: 0x0007C0EC File Offset: 0x0007A2EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650264, XrefRangeEnd = 650269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GeometryChangedEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x0007C13C File Offset: 0x0007A33C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650269, XrefRangeEnd = 650271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeometryChangedEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06001A1C RID: 6684 RVA: 0x0007C180 File Offset: 0x0007A380
		// (set) Token: 0x06001A1D RID: 6685 RVA: 0x0007C1D0 File Offset: 0x0007A3D0
		public unsafe Rect oldRect
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeometryChangedEvent.NativeMethodInfoPtr_get_oldRect_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeometryChangedEvent.NativeMethodInfoPtr_set_oldRect_Private_set_Void_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06001A1E RID: 6686 RVA: 0x0007C224 File Offset: 0x0007A424
		// (set) Token: 0x06001A1F RID: 6687 RVA: 0x0007C274 File Offset: 0x0007A474
		public unsafe Rect newRect
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeometryChangedEvent.NativeMethodInfoPtr_get_newRect_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeometryChangedEvent.NativeMethodInfoPtr_set_newRect_Private_set_Void_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06001A20 RID: 6688 RVA: 0x0007C2C8 File Offset: 0x0007A4C8
		// (set) Token: 0x06001A21 RID: 6689 RVA: 0x0007C318 File Offset: 0x0007A518
		public unsafe int layoutPass
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 325682, RefRangeEnd = 325683, XrefRangeStart = 325682, XrefRangeEnd = 325683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeometryChangedEvent.NativeMethodInfoPtr_get_layoutPass_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeometryChangedEvent.NativeMethodInfoPtr_set_layoutPass_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x0007C36C File Offset: 0x0007A56C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650271, XrefRangeEnd = 650279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GeometryChangedEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeometryChangedEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x0007C3B8 File Offset: 0x0007A5B8
		// Note: this type is marked as 'beforefieldinit'.
		static GeometryChangedEvent()
		{
			Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "GeometryChangedEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr);
			GeometryChangedEvent.NativeFieldInfoPtr_field_Private_Rect_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr, "<oldRect>k__BackingField");
			GeometryChangedEvent.NativeFieldInfoPtr_field_Private_Rect_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr, "<newRect>k__BackingField");
			GeometryChangedEvent.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr, "<layoutPass>k__BackingField");
			GeometryChangedEvent.NativeMethodInfoPtr_GetPooled_Public_Static_GeometryChangedEvent_Rect_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr, 100666299);
			GeometryChangedEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr, 100666300);
			GeometryChangedEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr, 100666301);
			GeometryChangedEvent.NativeMethodInfoPtr_get_oldRect_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr, 100666302);
			GeometryChangedEvent.NativeMethodInfoPtr_set_oldRect_Private_set_Void_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr, 100666303);
			GeometryChangedEvent.NativeMethodInfoPtr_get_newRect_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr, 100666304);
			GeometryChangedEvent.NativeMethodInfoPtr_set_newRect_Private_set_Void_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr, 100666305);
			GeometryChangedEvent.NativeMethodInfoPtr_get_layoutPass_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr, 100666306);
			GeometryChangedEvent.NativeMethodInfoPtr_set_layoutPass_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr, 100666307);
			GeometryChangedEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeometryChangedEvent>.NativeClassPtr, 100666308);
		}

		// Token: 0x06001A24 RID: 6692 RVA: 0x0007C4EC File Offset: 0x0007A6EC
		public GeometryChangedEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06001A25 RID: 6693 RVA: 0x0007C4F8 File Offset: 0x0007A6F8
		// (set) Token: 0x06001A26 RID: 6694 RVA: 0x0007C520 File Offset: 0x0007A720
		public unsafe Rect field_Private_Rect_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeometryChangedEvent.NativeFieldInfoPtr_field_Private_Rect_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeometryChangedEvent.NativeFieldInfoPtr_field_Private_Rect_0)) = value;
			}
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06001A27 RID: 6695 RVA: 0x0007C544 File Offset: 0x0007A744
		// (set) Token: 0x06001A28 RID: 6696 RVA: 0x0007C56C File Offset: 0x0007A76C
		public unsafe Rect field_Private_Rect_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeometryChangedEvent.NativeFieldInfoPtr_field_Private_Rect_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeometryChangedEvent.NativeFieldInfoPtr_field_Private_Rect_1)) = value;
			}
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06001A29 RID: 6697 RVA: 0x0007C590 File Offset: 0x0007A790
		// (set) Token: 0x06001A2A RID: 6698 RVA: 0x0007C5B8 File Offset: 0x0007A7B8
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeometryChangedEvent.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeometryChangedEvent.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x040011F4 RID: 4596
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Rect_0;

		// Token: 0x040011F5 RID: 4597
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Rect_1;

		// Token: 0x040011F6 RID: 4598
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040011F7 RID: 4599
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_GeometryChangedEvent_Rect_Rect_0;

		// Token: 0x040011F8 RID: 4600
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x040011F9 RID: 4601
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x040011FA RID: 4602
		private static readonly IntPtr NativeMethodInfoPtr_get_oldRect_Public_get_Rect_0;

		// Token: 0x040011FB RID: 4603
		private static readonly IntPtr NativeMethodInfoPtr_set_oldRect_Private_set_Void_Rect_0;

		// Token: 0x040011FC RID: 4604
		private static readonly IntPtr NativeMethodInfoPtr_get_newRect_Public_get_Rect_0;

		// Token: 0x040011FD RID: 4605
		private static readonly IntPtr NativeMethodInfoPtr_set_newRect_Private_set_Void_Rect_0;

		// Token: 0x040011FE RID: 4606
		private static readonly IntPtr NativeMethodInfoPtr_get_layoutPass_Internal_get_Int32_0;

		// Token: 0x040011FF RID: 4607
		private static readonly IntPtr NativeMethodInfoPtr_set_layoutPass_Internal_set_Void_Int32_0;

		// Token: 0x04001200 RID: 4608
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
