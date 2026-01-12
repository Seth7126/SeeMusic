using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001FE RID: 510
	public class WheelEvent : MouseEventBase<WheelEvent>
	{
		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06001AA7 RID: 6823 RVA: 0x0007EED0 File Offset: 0x0007D0D0
		// (set) Token: 0x06001AA8 RID: 6824 RVA: 0x0007EF20 File Offset: 0x0007D120
		public unsafe Vector3 delta
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WheelEvent.NativeMethodInfoPtr_get_delta_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WheelEvent.NativeMethodInfoPtr_set_delta_Private_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x0007EF74 File Offset: 0x0007D174
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 650773, RefRangeEnd = 650774, XrefRangeStart = 650761, XrefRangeEnd = 650773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static WheelEvent GetPooled(Event systemEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(systemEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WheelEvent.NativeMethodInfoPtr_GetPooled_Public_Static_WheelEvent_Event_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WheelEvent>(intPtr3) : null;
			}
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x0007EFD4 File Offset: 0x0007D1D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 650777, RefRangeEnd = 650778, XrefRangeStart = 650774, XrefRangeEnd = 650777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WheelEvent GetPooled(Vector3 delta, IPointerEvent pointerEvent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delta;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pointerEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WheelEvent.NativeMethodInfoPtr_GetPooled_Internal_Static_WheelEvent_Vector3_IPointerEvent_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WheelEvent>(intPtr3) : null;
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x0007F048 File Offset: 0x0007D248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650778, XrefRangeEnd = 650783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WheelEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x0007F098 File Offset: 0x0007D298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650783, XrefRangeEnd = 650785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WheelEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x0007F0DC File Offset: 0x0007D2DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650785, XrefRangeEnd = 650790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WheelEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WheelEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WheelEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x0007F128 File Offset: 0x0007D328
		// Note: this type is marked as 'beforefieldinit'.
		static WheelEvent()
		{
			Il2CppClassPointerStore<WheelEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "WheelEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WheelEvent>.NativeClassPtr);
			WheelEvent.NativeFieldInfoPtr_field_Private_Vector3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WheelEvent>.NativeClassPtr, "<delta>k__BackingField");
			WheelEvent.NativeMethodInfoPtr_get_delta_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WheelEvent>.NativeClassPtr, 100666391);
			WheelEvent.NativeMethodInfoPtr_set_delta_Private_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WheelEvent>.NativeClassPtr, 100666392);
			WheelEvent.NativeMethodInfoPtr_GetPooled_Public_Static_WheelEvent_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WheelEvent>.NativeClassPtr, 100666393);
			WheelEvent.NativeMethodInfoPtr_GetPooled_Internal_Static_WheelEvent_Vector3_IPointerEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WheelEvent>.NativeClassPtr, 100666394);
			WheelEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WheelEvent>.NativeClassPtr, 100666395);
			WheelEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WheelEvent>.NativeClassPtr, 100666396);
			WheelEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WheelEvent>.NativeClassPtr, 100666397);
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x0007F1F8 File Offset: 0x0007D3F8
		public WheelEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06001AB0 RID: 6832 RVA: 0x0007F204 File Offset: 0x0007D404
		// (set) Token: 0x06001AB1 RID: 6833 RVA: 0x0007F22C File Offset: 0x0007D42C
		public unsafe Vector3 field_Private_Vector3_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WheelEvent.NativeFieldInfoPtr_field_Private_Vector3_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WheelEvent.NativeFieldInfoPtr_field_Private_Vector3_0)) = value;
			}
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x00003789 File Offset: 0x00001989
		public static WheelEvent GetPooled(Vector3 delta, Vector3 mousePosition)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04001261 RID: 4705
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector3_0;

		// Token: 0x04001262 RID: 4706
		private static readonly IntPtr NativeMethodInfoPtr_get_delta_Public_get_Vector3_0;

		// Token: 0x04001263 RID: 4707
		private static readonly IntPtr NativeMethodInfoPtr_set_delta_Private_set_Void_Vector3_0;

		// Token: 0x04001264 RID: 4708
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_WheelEvent_Event_0;

		// Token: 0x04001265 RID: 4709
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Internal_Static_WheelEvent_Vector3_IPointerEvent_0;

		// Token: 0x04001266 RID: 4710
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x04001267 RID: 4711
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x04001268 RID: 4712
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
