using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200002A RID: 42
	public sealed class EventDispatcherGate : ValueType
	{
		// Token: 0x060001B5 RID: 437 RVA: 0x0000994C File Offset: 0x00007B4C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 622020, RefRangeEnd = 622032, XrefRangeStart = 622019, XrefRangeEnd = 622020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventDispatcherGate(EventDispatcher d)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventDispatcherGate>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcherGate.NativeMethodInfoPtr__ctor_Public_Void_EventDispatcher_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x000099B4 File Offset: 0x00007BB4
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 622037, RefRangeEnd = 622061, XrefRangeStart = 622032, XrefRangeEnd = 622037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcherGate.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000099FC File Offset: 0x00007BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622061, XrefRangeEnd = 622062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(EventDispatcherGate other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcherGate.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_EventDispatcherGate_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00009A70 File Offset: 0x00007C70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622062, XrefRangeEnd = 622066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcherGate.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00009ADC File Offset: 0x00007CDC
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcherGate.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00009B34 File Offset: 0x00007D34
		// Note: this type is marked as 'beforefieldinit'.
		static EventDispatcherGate()
		{
			Il2CppClassPointerStore<EventDispatcherGate>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "EventDispatcherGate");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventDispatcherGate>.NativeClassPtr);
			EventDispatcherGate.NativeFieldInfoPtr_m_Dispatcher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDispatcherGate>.NativeClassPtr, "m_Dispatcher");
			EventDispatcherGate.NativeMethodInfoPtr__ctor_Public_Void_EventDispatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcherGate>.NativeClassPtr, 100663478);
			EventDispatcherGate.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcherGate>.NativeClassPtr, 100663479);
			EventDispatcherGate.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_EventDispatcherGate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcherGate>.NativeClassPtr, 100663480);
			EventDispatcherGate.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcherGate>.NativeClassPtr, 100663481);
			EventDispatcherGate.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcherGate>.NativeClassPtr, 100663482);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000679C File Offset: 0x0000499C
		public EventDispatcherGate(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00009BDC File Offset: 0x00007DDC
		public EventDispatcherGate()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventDispatcherGate>.NativeClassPtr))
		{
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00009BF0 File Offset: 0x00007DF0
		// (set) Token: 0x060001BE RID: 446 RVA: 0x00009C24 File Offset: 0x00007E24
		public unsafe EventDispatcher m_Dispatcher
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcherGate.NativeFieldInfoPtr_m_Dispatcher);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventDispatcher>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcherGate.NativeFieldInfoPtr_m_Dispatcher), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00009C4C File Offset: 0x00007E4C
		public static bool operator ==(EventDispatcherGate left, EventDispatcherGate right)
		{
			return left.Equals(right);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00009C68 File Offset: 0x00007E68
		public static bool operator !=(EventDispatcherGate left, EventDispatcherGate right)
		{
			return !left.Equals(right);
		}

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeFieldInfoPtr_m_Dispatcher;

		// Token: 0x0400011E RID: 286
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EventDispatcher_0;

		// Token: 0x0400011F RID: 287
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000120 RID: 288
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_EventDispatcherGate_0;

		// Token: 0x04000121 RID: 289
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000122 RID: 290
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
