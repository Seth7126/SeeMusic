using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.Serialization;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000D6 RID: 214
	public sealed class SerializationErrorCallback : MulticastDelegate
	{
		// Token: 0x06000989 RID: 2441 RVA: 0x00034934 File Offset: 0x00032B34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 890042, XrefRangeEnd = 890054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializationErrorCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializationErrorCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationErrorCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x000349AC File Offset: 0x00032BAC
		[CallerCount(0)]
		public unsafe void Invoke(Object o, StreamingContext context, ErrorContext errorContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorContext);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationErrorCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_StreamingContext_ErrorContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00034A3C File Offset: 0x00032C3C
		// Note: this type is marked as 'beforefieldinit'.
		static SerializationErrorCallback()
		{
			Il2CppClassPointerStore<SerializationErrorCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "SerializationErrorCallback");
			SerializationErrorCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationErrorCallback>.NativeClassPtr, 100664495);
			SerializationErrorCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_StreamingContext_ErrorContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationErrorCallback>.NativeClassPtr, 100664496);
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x0001EFF8 File Offset: 0x0001D1F8
		public SerializationErrorCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00034A8A File Offset: 0x00032C8A
		public static implicit operator SerializationErrorCallback(Action<Object, StreamingContext, ErrorContext> A_0)
		{
			return DelegateSupport.ConvertDelegate<SerializationErrorCallback>(A_0);
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00034A92 File Offset: 0x00032C92
		public static SerializationErrorCallback operator +(SerializationErrorCallback A_0, SerializationErrorCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<SerializationErrorCallback>();
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00034AA0 File Offset: 0x00032CA0
		public static SerializationErrorCallback operator -(SerializationErrorCallback A_0, SerializationErrorCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<SerializationErrorCallback>();
			}
			return delegate2;
		}

		// Token: 0x04000753 RID: 1875
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000754 RID: 1876
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_StreamingContext_ErrorContext_0;
	}
}
