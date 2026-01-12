using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000F9 RID: 249
	public sealed class ObjectConstructor<T> : MulticastDelegate
	{
		// Token: 0x06000C2D RID: 3117 RVA: 0x00043FA0 File Offset: 0x000421A0
		[CallerCount(294)]
		[CachedScanResults(RefRangeStart = 571959, RefRangeEnd = 572253, XrefRangeStart = 571959, XrefRangeEnd = 572253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectConstructor(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectConstructor<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectConstructor<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x00044018 File Offset: 0x00042218
		[CallerCount(0)]
		public unsafe Object Invoke(Il2CppReferenceArray<Object> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<Object>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectConstructor<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x0004409C File Offset: 0x0004229C
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectConstructor()
		{
			Il2CppClassPointerStore<ObjectConstructor<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "ObjectConstructor`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			ObjectConstructor<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectConstructor<T>>.NativeClassPtr, 100664847);
			ObjectConstructor<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectConstructor<T>>.NativeClassPtr, 100664848);
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x0001EFF8 File Offset: 0x0001D1F8
		public ObjectConstructor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x00044125 File Offset: 0x00042325
		public static implicit operator ObjectConstructor<T>(Func<Il2CppReferenceArray<Object>, Object> A_0)
		{
			return DelegateSupport.ConvertDelegate<ObjectConstructor<T>>(A_0);
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x0004412D File Offset: 0x0004232D
		public static ObjectConstructor<T>operator +(ObjectConstructor<T> A_0, ObjectConstructor<T> A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<ObjectConstructor<T>>();
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x0004413B File Offset: 0x0004233B
		public static ObjectConstructor<T>operator -(ObjectConstructor<T> A_0, ObjectConstructor<T> A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<ObjectConstructor<T>>();
			}
			return delegate2;
		}

		// Token: 0x04000938 RID: 2360
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000939 RID: 2361
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_Il2CppReferenceArray_1_Object_0;
	}
}
