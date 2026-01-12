using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004B4 RID: 1204
	public sealed class DeserializationEventHandler : MulticastDelegate
	{
		// Token: 0x06003A50 RID: 14928 RVA: 0x0014204C File Offset: 0x0014024C
		[CallerCount(75)]
		[CachedScanResults(RefRangeStart = 325589, RefRangeEnd = 325664, XrefRangeStart = 325589, XrefRangeEnd = 325664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DeserializationEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeserializationEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeserializationEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003A51 RID: 14929 RVA: 0x001420C4 File Offset: 0x001402C4
		[CallerCount(0)]
		public unsafe void Invoke(Object sender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeserializationEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003A52 RID: 14930 RVA: 0x00142120 File Offset: 0x00140320
		// Note: this type is marked as 'beforefieldinit'.
		static DeserializationEventHandler()
		{
			Il2CppClassPointerStore<DeserializationEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "DeserializationEventHandler");
			DeserializationEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeserializationEventHandler>.NativeClassPtr, 100671363);
			DeserializationEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeserializationEventHandler>.NativeClassPtr, 100671364);
		}

		// Token: 0x06003A53 RID: 14931 RVA: 0x00005EF1 File Offset: 0x000040F1
		public DeserializationEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06003A54 RID: 14932 RVA: 0x0014216E File Offset: 0x0014036E
		public static implicit operator DeserializationEventHandler(Action<Object> A_0)
		{
			return DelegateSupport.ConvertDelegate<DeserializationEventHandler>(A_0);
		}

		// Token: 0x06003A55 RID: 14933 RVA: 0x00142176 File Offset: 0x00140376
		public static DeserializationEventHandler operator +(DeserializationEventHandler A_0, DeserializationEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<DeserializationEventHandler>();
		}

		// Token: 0x06003A56 RID: 14934 RVA: 0x00142184 File Offset: 0x00140384
		public static DeserializationEventHandler operator -(DeserializationEventHandler A_0, DeserializationEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<DeserializationEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x040031A7 RID: 12711
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040031A8 RID: 12712
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0;
	}
}
