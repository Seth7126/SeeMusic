using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002BE RID: 702
	public sealed class ListChangedEventHandler : MulticastDelegate
	{
		// Token: 0x060028D2 RID: 10450 RVA: 0x000CB9D4 File Offset: 0x000C9BD4
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ListChangedEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListChangedEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListChangedEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028D3 RID: 10451 RVA: 0x000CBA4C File Offset: 0x000C9C4C
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, ListChangedEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListChangedEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_ListChangedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028D4 RID: 10452 RVA: 0x000CBAC0 File Offset: 0x000C9CC0
		// Note: this type is marked as 'beforefieldinit'.
		static ListChangedEventHandler()
		{
			Il2CppClassPointerStore<ListChangedEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "ListChangedEventHandler");
			ListChangedEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListChangedEventHandler>.NativeClassPtr, 100668163);
			ListChangedEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_ListChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListChangedEventHandler>.NativeClassPtr, 100668164);
		}

		// Token: 0x060028D5 RID: 10453 RVA: 0x00003A93 File Offset: 0x00001C93
		public ListChangedEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060028D6 RID: 10454 RVA: 0x000CBB0E File Offset: 0x000C9D0E
		public static implicit operator ListChangedEventHandler(Action<Object, ListChangedEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<ListChangedEventHandler>(A_0);
		}

		// Token: 0x060028D7 RID: 10455 RVA: 0x000CBB16 File Offset: 0x000C9D16
		public static ListChangedEventHandler operator +(ListChangedEventHandler A_0, ListChangedEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<ListChangedEventHandler>();
		}

		// Token: 0x060028D8 RID: 10456 RVA: 0x000CBB24 File Offset: 0x000C9D24
		public static ListChangedEventHandler operator -(ListChangedEventHandler A_0, ListChangedEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<ListChangedEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x04002039 RID: 8249
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x0400203A RID: 8250
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_ListChangedEventArgs_0;
	}
}
