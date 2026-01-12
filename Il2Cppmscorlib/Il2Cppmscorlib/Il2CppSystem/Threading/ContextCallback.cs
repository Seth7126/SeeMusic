using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000284 RID: 644
	public sealed class ContextCallback : MulticastDelegate
	{
		// Token: 0x06001F50 RID: 8016 RVA: 0x000B82A4 File Offset: 0x000B64A4
		[CallerCount(211)]
		[CachedScanResults(RefRangeStart = 517554, RefRangeEnd = 517765, XrefRangeStart = 517554, XrefRangeEnd = 517765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContextCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x000B831C File Offset: 0x000B651C
		[CallerCount(0)]
		public unsafe void Invoke(Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x000B8378 File Offset: 0x000B6578
		// Note: this type is marked as 'beforefieldinit'.
		static ContextCallback()
		{
			Il2CppClassPointerStore<ContextCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ContextCallback");
			ContextCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextCallback>.NativeClassPtr, 100668025);
			ContextCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextCallback>.NativeClassPtr, 100668026);
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x00005EF1 File Offset: 0x000040F1
		public ContextCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001F54 RID: 8020 RVA: 0x000B83C6 File Offset: 0x000B65C6
		public static implicit operator ContextCallback(Action<Object> A_0)
		{
			return DelegateSupport.ConvertDelegate<ContextCallback>(A_0);
		}

		// Token: 0x06001F55 RID: 8021 RVA: 0x000B83CE File Offset: 0x000B65CE
		public static ContextCallback operator +(ContextCallback A_0, ContextCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<ContextCallback>();
		}

		// Token: 0x06001F56 RID: 8022 RVA: 0x000B83DC File Offset: 0x000B65DC
		public static ContextCallback operator -(ContextCallback A_0, ContextCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<ContextCallback>();
			}
			return delegate2;
		}

		// Token: 0x04001E0F RID: 7695
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001E10 RID: 7696
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0;
	}
}
