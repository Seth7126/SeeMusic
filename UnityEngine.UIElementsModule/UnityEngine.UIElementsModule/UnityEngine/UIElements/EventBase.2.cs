using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001D3 RID: 467
	public class EventBase<T> : EventBase where T : EventBase<T>, new()
	{
		// Token: 0x06001930 RID: 6448 RVA: 0x00077728 File Offset: 0x00075928
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 649416, RefRangeEnd = 649421, XrefRangeStart = 649415, XrefRangeEnd = 649416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventBase<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x00077774 File Offset: 0x00075974
		[CallerCount(93)]
		[CachedScanResults(RefRangeStart = 649425, RefRangeEnd = 649518, XrefRangeStart = 649421, XrefRangeEnd = 649425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long TypeId()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase<T>.NativeMethodInfoPtr_TypeId_Public_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x000777B8 File Offset: 0x000759B8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 649525, RefRangeEnd = 649529, XrefRangeStart = 649518, XrefRangeEnd = 649525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventBase<T>.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x00077808 File Offset: 0x00075A08
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 649537, RefRangeEnd = 649547, XrefRangeStart = 649529, XrefRangeEnd = 649537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetPooled()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x00077848 File Offset: 0x00075A48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649547, XrefRangeEnd = 649553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetPooled(EventBase e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase<T>.NativeMethodInfoPtr_GetPooled_Internal_Static_T_EventBase_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x000778A0 File Offset: 0x00075AA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649553, XrefRangeEnd = 649562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleasePooled(T evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = evt;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref evt;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EventBase<T>.NativeMethodInfoPtr_ReleasePooled_Private_Static_Void_T_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x00077928 File Offset: 0x00075B28
		[CallerCount(0)]
		public unsafe override void Acquire()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventBase<T>.NativeMethodInfoPtr_Acquire_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x00077978 File Offset: 0x00075B78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649562, XrefRangeEnd = 649566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventBase<T>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06001938 RID: 6456 RVA: 0x000779BC File Offset: 0x00075BBC
		public unsafe override long eventTypeId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649566, XrefRangeEnd = 649568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventBase<T>.NativeMethodInfoPtr_get_eventTypeId_Public_Virtual_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x00077A18 File Offset: 0x00075C18
		// Note: this type is marked as 'beforefieldinit'.
		static EventBase()
		{
			Il2CppClassPointerStore<EventBase<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "EventBase`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventBase<T>>.NativeClassPtr);
			EventBase<T>.NativeFieldInfoPtr_s_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase<T>>.NativeClassPtr, "s_TypeId");
			EventBase<T>.NativeFieldInfoPtr_s_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase<T>>.NativeClassPtr, "s_Pool");
			EventBase<T>.NativeFieldInfoPtr_m_RefCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventBase<T>>.NativeClassPtr, "m_RefCount");
			EventBase<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase<T>>.NativeClassPtr, 100666172);
			EventBase<T>.NativeMethodInfoPtr_TypeId_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase<T>>.NativeClassPtr, 100666173);
			EventBase<T>.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase<T>>.NativeClassPtr, 100666174);
			EventBase<T>.NativeMethodInfoPtr_GetPooled_Public_Static_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase<T>>.NativeClassPtr, 100666175);
			EventBase<T>.NativeMethodInfoPtr_GetPooled_Internal_Static_T_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase<T>>.NativeClassPtr, 100666176);
			EventBase<T>.NativeMethodInfoPtr_ReleasePooled_Private_Static_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase<T>>.NativeClassPtr, 100666177);
			EventBase<T>.NativeMethodInfoPtr_Acquire_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase<T>>.NativeClassPtr, 100666178);
			EventBase<T>.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase<T>>.NativeClassPtr, 100666179);
			EventBase<T>.NativeMethodInfoPtr_get_eventTypeId_Public_Virtual_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventBase<T>>.NativeClassPtr, 100666180);
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x00077B73 File Offset: 0x00075D73
		public EventBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x0600193B RID: 6459 RVA: 0x00077B7C File Offset: 0x00075D7C
		// (set) Token: 0x0600193C RID: 6460 RVA: 0x00077B9A File Offset: 0x00075D9A
		public unsafe static long s_TypeId
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(EventBase<T>.NativeFieldInfoPtr_s_TypeId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventBase<T>.NativeFieldInfoPtr_s_TypeId, (void*)(&value));
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x0600193D RID: 6461 RVA: 0x00077BAC File Offset: 0x00075DAC
		// (set) Token: 0x0600193E RID: 6462 RVA: 0x00077BD7 File Offset: 0x00075DD7
		public unsafe static ObjectPool<T> s_Pool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EventBase<T>.NativeFieldInfoPtr_s_Pool, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<T>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventBase<T>.NativeFieldInfoPtr_s_Pool, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x0600193F RID: 6463 RVA: 0x00077BEC File Offset: 0x00075DEC
		// (set) Token: 0x06001940 RID: 6464 RVA: 0x00077C14 File Offset: 0x00075E14
		public unsafe int m_RefCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase<T>.NativeFieldInfoPtr_m_RefCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventBase<T>.NativeFieldInfoPtr_m_RefCount)) = value;
			}
		}

		// Token: 0x04001149 RID: 4425
		private static readonly IntPtr NativeFieldInfoPtr_s_TypeId;

		// Token: 0x0400114A RID: 4426
		private static readonly IntPtr NativeFieldInfoPtr_s_Pool;

		// Token: 0x0400114B RID: 4427
		private static readonly IntPtr NativeFieldInfoPtr_m_RefCount;

		// Token: 0x0400114C RID: 4428
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0400114D RID: 4429
		private static readonly IntPtr NativeMethodInfoPtr_TypeId_Public_Static_Int64_0;

		// Token: 0x0400114E RID: 4430
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x0400114F RID: 4431
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_T_0;

		// Token: 0x04001150 RID: 4432
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Internal_Static_T_EventBase_0;

		// Token: 0x04001151 RID: 4433
		private static readonly IntPtr NativeMethodInfoPtr_ReleasePooled_Private_Static_Void_T_0;

		// Token: 0x04001152 RID: 4434
		private static readonly IntPtr NativeMethodInfoPtr_Acquire_Internal_Virtual_Void_0;

		// Token: 0x04001153 RID: 4435
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_Void_0;

		// Token: 0x04001154 RID: 4436
		private static readonly IntPtr NativeMethodInfoPtr_get_eventTypeId_Public_Virtual_get_Int64_0;
	}
}
