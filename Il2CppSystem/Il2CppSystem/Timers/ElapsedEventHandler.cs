using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Timers
{
	// Token: 0x020000D6 RID: 214
	public sealed class ElapsedEventHandler : MulticastDelegate
	{
		// Token: 0x06000924 RID: 2340 RVA: 0x000302E8 File Offset: 0x0002E4E8
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ElapsedEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ElapsedEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElapsedEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x00030360 File Offset: 0x0002E560
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, ElapsedEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElapsedEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_ElapsedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x000303D4 File Offset: 0x0002E5D4
		// Note: this type is marked as 'beforefieldinit'.
		static ElapsedEventHandler()
		{
			Il2CppClassPointerStore<ElapsedEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Timers", "ElapsedEventHandler");
			ElapsedEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElapsedEventHandler>.NativeClassPtr, 100664412);
			ElapsedEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_ElapsedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElapsedEventHandler>.NativeClassPtr, 100664413);
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00003A93 File Offset: 0x00001C93
		public ElapsedEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x00030422 File Offset: 0x0002E622
		public static implicit operator ElapsedEventHandler(Action<Object, ElapsedEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<ElapsedEventHandler>(A_0);
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0003042A File Offset: 0x0002E62A
		public static ElapsedEventHandler operator +(ElapsedEventHandler A_0, ElapsedEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<ElapsedEventHandler>();
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00030438 File Offset: 0x0002E638
		public static ElapsedEventHandler operator -(ElapsedEventHandler A_0, ElapsedEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<ElapsedEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x04000772 RID: 1906
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000773 RID: 1907
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_ElapsedEventArgs_0;
	}
}
