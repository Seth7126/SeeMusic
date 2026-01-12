using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020001DA RID: 474
	public class EventCallbackListPool : Object
	{
		// Token: 0x0600195D RID: 6493 RVA: 0x000784FC File Offset: 0x000766FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649585, XrefRangeEnd = 649591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventCallbackList Get(EventCallbackList initializer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(initializer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackListPool.NativeMethodInfoPtr_Get_Public_EventCallbackList_EventCallbackList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventCallbackList>(intPtr3) : null;
			}
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x0007856C File Offset: 0x0007676C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649591, XrefRangeEnd = 649597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release(EventCallbackList element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackListPool.NativeMethodInfoPtr_Release_Public_Void_EventCallbackList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x000785C8 File Offset: 0x000767C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649597, XrefRangeEnd = 649606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventCallbackListPool()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventCallbackListPool>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackListPool.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x00078614 File Offset: 0x00076814
		// Note: this type is marked as 'beforefieldinit'.
		static EventCallbackListPool()
		{
			Il2CppClassPointerStore<EventCallbackListPool>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "EventCallbackListPool");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventCallbackListPool>.NativeClassPtr);
			EventCallbackListPool.NativeFieldInfoPtr_m_Stack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventCallbackListPool>.NativeClassPtr, "m_Stack");
			EventCallbackListPool.NativeMethodInfoPtr_Get_Public_EventCallbackList_EventCallbackList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackListPool>.NativeClassPtr, 100666193);
			EventCallbackListPool.NativeMethodInfoPtr_Release_Public_Void_EventCallbackList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackListPool>.NativeClassPtr, 100666194);
			EventCallbackListPool.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackListPool>.NativeClassPtr, 100666195);
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x000022B4 File Offset: 0x000004B4
		public EventCallbackListPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06001962 RID: 6498 RVA: 0x00078694 File Offset: 0x00076894
		// (set) Token: 0x06001963 RID: 6499 RVA: 0x000786C8 File Offset: 0x000768C8
		public unsafe Stack<EventCallbackList> m_Stack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackListPool.NativeFieldInfoPtr_m_Stack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<EventCallbackList>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackListPool.NativeFieldInfoPtr_m_Stack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400116D RID: 4461
		private static readonly IntPtr NativeFieldInfoPtr_m_Stack;

		// Token: 0x0400116E RID: 4462
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_EventCallbackList_EventCallbackList_0;

		// Token: 0x0400116F RID: 4463
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_EventCallbackList_0;

		// Token: 0x04001170 RID: 4464
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
