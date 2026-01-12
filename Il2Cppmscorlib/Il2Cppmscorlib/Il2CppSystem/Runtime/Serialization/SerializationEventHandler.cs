using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004B5 RID: 1205
	public sealed class SerializationEventHandler : MulticastDelegate
	{
		// Token: 0x06003A57 RID: 14935 RVA: 0x00142198 File Offset: 0x00140398
		[CallerCount(106)]
		[CachedScanResults(RefRangeStart = 319491, RefRangeEnd = 319597, XrefRangeStart = 319491, XrefRangeEnd = 319597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializationEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializationEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003A58 RID: 14936 RVA: 0x00142210 File Offset: 0x00140410
		[CallerCount(0)]
		public unsafe void Invoke(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003A59 RID: 14937 RVA: 0x00142270 File Offset: 0x00140470
		// Note: this type is marked as 'beforefieldinit'.
		static SerializationEventHandler()
		{
			Il2CppClassPointerStore<SerializationEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "SerializationEventHandler");
			SerializationEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEventHandler>.NativeClassPtr, 100671365);
			SerializationEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationEventHandler>.NativeClassPtr, 100671366);
		}

		// Token: 0x06003A5A RID: 14938 RVA: 0x00005EF1 File Offset: 0x000040F1
		public SerializationEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06003A5B RID: 14939 RVA: 0x001422BE File Offset: 0x001404BE
		public static implicit operator SerializationEventHandler(Action<StreamingContext> A_0)
		{
			return DelegateSupport.ConvertDelegate<SerializationEventHandler>(A_0);
		}

		// Token: 0x06003A5C RID: 14940 RVA: 0x001422C6 File Offset: 0x001404C6
		public static SerializationEventHandler operator +(SerializationEventHandler A_0, SerializationEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<SerializationEventHandler>();
		}

		// Token: 0x06003A5D RID: 14941 RVA: 0x001422D4 File Offset: 0x001404D4
		public static SerializationEventHandler operator -(SerializationEventHandler A_0, SerializationEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<SerializationEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x040031A9 RID: 12713
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040031AA RID: 12714
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_StreamingContext_0;
	}
}
