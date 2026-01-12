using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002CA RID: 714
	public sealed class RefreshEventHandler : MulticastDelegate
	{
		// Token: 0x06002999 RID: 10649 RVA: 0x000D00D4 File Offset: 0x000CE2D4
		[CallerCount(75)]
		[CachedScanResults(RefRangeStart = 325589, RefRangeEnd = 325664, XrefRangeStart = 325589, XrefRangeEnd = 325664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RefreshEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RefreshEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RefreshEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600299A RID: 10650 RVA: 0x000D014C File Offset: 0x000CE34C
		[CallerCount(0)]
		public unsafe void Invoke(RefreshEventArgs e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RefreshEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_RefreshEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x000D01A8 File Offset: 0x000CE3A8
		// Note: this type is marked as 'beforefieldinit'.
		static RefreshEventHandler()
		{
			Il2CppClassPointerStore<RefreshEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "RefreshEventHandler");
			RefreshEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RefreshEventHandler>.NativeClassPtr, 100668280);
			RefreshEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_RefreshEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RefreshEventHandler>.NativeClassPtr, 100668281);
		}

		// Token: 0x0600299C RID: 10652 RVA: 0x00003A93 File Offset: 0x00001C93
		public RefreshEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x000D01F6 File Offset: 0x000CE3F6
		public static implicit operator RefreshEventHandler(Action<RefreshEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<RefreshEventHandler>(A_0);
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x000D01FE File Offset: 0x000CE3FE
		public static RefreshEventHandler operator +(RefreshEventHandler A_0, RefreshEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<RefreshEventHandler>();
		}

		// Token: 0x0600299F RID: 10655 RVA: 0x000D020C File Offset: 0x000CE40C
		public static RefreshEventHandler operator -(RefreshEventHandler A_0, RefreshEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<RefreshEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x040020D2 RID: 8402
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040020D3 RID: 8403
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_RefreshEventArgs_0;
	}
}
