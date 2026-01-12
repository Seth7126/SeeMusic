using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000169 RID: 361
	[Serializable]
	public sealed class UnhandledExceptionEventHandler : MulticastDelegate
	{
		// Token: 0x0600131A RID: 4890 RVA: 0x00074274 File Offset: 0x00072474
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnhandledExceptionEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnhandledExceptionEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnhandledExceptionEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x000742EC File Offset: 0x000724EC
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, UnhandledExceptionEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnhandledExceptionEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_UnhandledExceptionEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x00074360 File Offset: 0x00072560
		// Note: this type is marked as 'beforefieldinit'.
		static UnhandledExceptionEventHandler()
		{
			Il2CppClassPointerStore<UnhandledExceptionEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "UnhandledExceptionEventHandler");
			UnhandledExceptionEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnhandledExceptionEventHandler>.NativeClassPtr, 100666319);
			UnhandledExceptionEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_UnhandledExceptionEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnhandledExceptionEventHandler>.NativeClassPtr, 100666320);
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x00005EF1 File Offset: 0x000040F1
		public UnhandledExceptionEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x000743AE File Offset: 0x000725AE
		public static implicit operator UnhandledExceptionEventHandler(Action<Object, UnhandledExceptionEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<UnhandledExceptionEventHandler>(A_0);
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x000743B6 File Offset: 0x000725B6
		public static UnhandledExceptionEventHandler operator +(UnhandledExceptionEventHandler A_0, UnhandledExceptionEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<UnhandledExceptionEventHandler>();
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x000743C4 File Offset: 0x000725C4
		public static UnhandledExceptionEventHandler operator -(UnhandledExceptionEventHandler A_0, UnhandledExceptionEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<UnhandledExceptionEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x04001150 RID: 4432
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001151 RID: 4433
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_UnhandledExceptionEventArgs_0;
	}
}
