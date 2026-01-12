using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000225 RID: 549
	public sealed class ClickEvent : PointerEventBase<ClickEvent>
	{
		// Token: 0x06001C1E RID: 7198 RVA: 0x00085D88 File Offset: 0x00083F88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652040, XrefRangeEnd = 652043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClickEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x00085DCC File Offset: 0x00083FCC
		[CallerCount(0)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClickEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C20 RID: 7200 RVA: 0x00085E10 File Offset: 0x00084010
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652043, XrefRangeEnd = 652046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ClickEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClickEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClickEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C21 RID: 7201 RVA: 0x00085E5C File Offset: 0x0008405C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 652050, RefRangeEnd = 652051, XrefRangeStart = 652046, XrefRangeEnd = 652050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ClickEvent GetPooled(PointerUpEvent pointerEvent, int clickCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pointerEvent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clickCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClickEvent.NativeMethodInfoPtr_GetPooled_Internal_Static_ClickEvent_PointerUpEvent_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ClickEvent>(intPtr3) : null;
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x00085ED0 File Offset: 0x000840D0
		// Note: this type is marked as 'beforefieldinit'.
		static ClickEvent()
		{
			Il2CppClassPointerStore<ClickEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ClickEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClickEvent>.NativeClassPtr);
			ClickEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClickEvent>.NativeClassPtr, 100666596);
			ClickEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClickEvent>.NativeClassPtr, 100666597);
			ClickEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClickEvent>.NativeClassPtr, 100666598);
			ClickEvent.NativeMethodInfoPtr_GetPooled_Internal_Static_ClickEvent_PointerUpEvent_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClickEvent>.NativeClassPtr, 100666599);
		}

		// Token: 0x06001C23 RID: 7203 RVA: 0x00085F50 File Offset: 0x00084150
		public ClickEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400136A RID: 4970
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x0400136B RID: 4971
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x0400136C RID: 4972
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400136D RID: 4973
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Internal_Static_ClickEvent_PointerUpEvent_Int32_0;
	}
}
