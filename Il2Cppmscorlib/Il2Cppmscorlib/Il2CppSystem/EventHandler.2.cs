using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem
{
	// Token: 0x020000DE RID: 222
	public sealed class EventHandler<TEventArgs> : MulticastDelegate
	{
		// Token: 0x06000BD2 RID: 3026 RVA: 0x00046714 File Offset: 0x00044914
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventHandler<TEventArgs>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventHandler<TEventArgs>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x0004678C File Offset: 0x0004498C
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, TEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TEventArgs).IsValueType)
			{
				TEventArgs teventArgs = e;
				intPtr = ((teventArgs is string) ? IL2CPP.ManagedStringToIl2Cpp(teventArgs as string) : IL2CPP.Il2CppObjectBaseToPtr(teventArgs as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref e;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(EventHandler<TEventArgs>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_TEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0004683C File Offset: 0x00044A3C
		// Note: this type is marked as 'beforefieldinit'.
		static EventHandler()
		{
			Il2CppClassPointerStore<EventHandler<TEventArgs>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "EventHandler`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEventArgs>.NativeClassPtr)) })).TypeHandle.value);
			EventHandler<TEventArgs>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventHandler<TEventArgs>>.NativeClassPtr, 100665072);
			EventHandler<TEventArgs>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_TEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventHandler<TEventArgs>>.NativeClassPtr, 100665073);
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00005EF1 File Offset: 0x000040F1
		public EventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x000468C5 File Offset: 0x00044AC5
		public static implicit operator EventHandler<TEventArgs>(Action<Object, TEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<EventHandler<TEventArgs>>(A_0);
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x000468CD File Offset: 0x00044ACD
		public static EventHandler<TEventArgs>operator +(EventHandler<TEventArgs> A_0, EventHandler<TEventArgs> A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<EventHandler<TEventArgs>>();
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x000468DB File Offset: 0x00044ADB
		public static EventHandler<TEventArgs>operator -(EventHandler<TEventArgs> A_0, EventHandler<TEventArgs> A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<EventHandler<TEventArgs>>();
			}
			return delegate2;
		}

		// Token: 0x04000AA1 RID: 2721
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000AA2 RID: 2722
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_TEventArgs_0;
	}
}
