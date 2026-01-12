using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.Serialization;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000D5 RID: 213
	public sealed class SerializationCallback : MulticastDelegate
	{
		// Token: 0x06000982 RID: 2434 RVA: 0x000347CC File Offset: 0x000329CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 890041, RefRangeEnd = 890042, XrefRangeStart = 890029, XrefRangeEnd = 890041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializationCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializationCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00034844 File Offset: 0x00032A44
		[CallerCount(0)]
		public unsafe void Invoke(Object o, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x000348BC File Offset: 0x00032ABC
		// Note: this type is marked as 'beforefieldinit'.
		static SerializationCallback()
		{
			Il2CppClassPointerStore<SerializationCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "SerializationCallback");
			SerializationCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationCallback>.NativeClassPtr, 100664493);
			SerializationCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationCallback>.NativeClassPtr, 100664494);
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0001EFF8 File Offset: 0x0001D1F8
		public SerializationCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0003490A File Offset: 0x00032B0A
		public static implicit operator SerializationCallback(Action<Object, StreamingContext> A_0)
		{
			return DelegateSupport.ConvertDelegate<SerializationCallback>(A_0);
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00034912 File Offset: 0x00032B12
		public static SerializationCallback operator +(SerializationCallback A_0, SerializationCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<SerializationCallback>();
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00034920 File Offset: 0x00032B20
		public static SerializationCallback operator -(SerializationCallback A_0, SerializationCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<SerializationCallback>();
			}
			return delegate2;
		}

		// Token: 0x04000751 RID: 1873
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000752 RID: 1874
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_StreamingContext_0;
	}
}
