using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001D4 RID: 468
	public sealed class EventCallback<TEventType> : MulticastDelegate
	{
		// Token: 0x06001941 RID: 6465 RVA: 0x00077C38 File Offset: 0x00075E38
		[CallerCount(211)]
		[CachedScanResults(RefRangeStart = 517554, RefRangeEnd = 517765, XrefRangeStart = 517554, XrefRangeEnd = 517765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventCallback<TEventType>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallback<TEventType>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x00077CB0 File Offset: 0x00075EB0
		[CallerCount(0)]
		public unsafe void Invoke(TEventType evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TEventType).IsValueType)
				{
					TEventType teventType = evt;
					intPtr = ((teventType is string) ? IL2CPP.ManagedStringToIl2Cpp(teventType as string) : IL2CPP.Il2CppObjectBaseToPtr(teventType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref evt;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EventCallback<TEventType>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_TEventType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x00077D48 File Offset: 0x00075F48
		// Note: this type is marked as 'beforefieldinit'.
		static EventCallback()
		{
			Il2CppClassPointerStore<EventCallback<TEventType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "EventCallback`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEventType>.NativeClassPtr)) })).TypeHandle.value);
			EventCallback<TEventType>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallback<TEventType>>.NativeClassPtr, 100666182);
			EventCallback<TEventType>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_TEventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallback<TEventType>>.NativeClassPtr, 100666183);
		}

		// Token: 0x06001944 RID: 6468 RVA: 0x00002ABA File Offset: 0x00000CBA
		public EventCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x00077DD1 File Offset: 0x00075FD1
		public static implicit operator EventCallback<TEventType>(Action<TEventType> A_0)
		{
			return DelegateSupport.ConvertDelegate<EventCallback<TEventType>>(A_0);
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x00077DD9 File Offset: 0x00075FD9
		public static EventCallback<TEventType>operator +(EventCallback<TEventType> A_0, EventCallback<TEventType> A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<EventCallback<TEventType>>();
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x00077DE7 File Offset: 0x00075FE7
		public static EventCallback<TEventType>operator -(EventCallback<TEventType> A_0, EventCallback<TEventType> A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<EventCallback<TEventType>>();
			}
			return delegate2;
		}

		// Token: 0x04001155 RID: 4437
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001156 RID: 4438
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_TEventType_0;
	}
}
