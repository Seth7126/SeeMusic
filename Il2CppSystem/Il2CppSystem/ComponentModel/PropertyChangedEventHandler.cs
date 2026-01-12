using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002DC RID: 732
	public sealed class PropertyChangedEventHandler : MulticastDelegate
	{
		// Token: 0x06002A1D RID: 10781 RVA: 0x000D2E10 File Offset: 0x000D1010
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertyChangedEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PropertyChangedEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyChangedEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A1E RID: 10782 RVA: 0x000D2E88 File Offset: 0x000D1088
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, PropertyChangedEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyChangedEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_PropertyChangedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A1F RID: 10783 RVA: 0x000D2EFC File Offset: 0x000D10FC
		// Note: this type is marked as 'beforefieldinit'.
		static PropertyChangedEventHandler()
		{
			Il2CppClassPointerStore<PropertyChangedEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "PropertyChangedEventHandler");
			PropertyChangedEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyChangedEventHandler>.NativeClassPtr, 100668353);
			PropertyChangedEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_PropertyChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyChangedEventHandler>.NativeClassPtr, 100668354);
		}

		// Token: 0x06002A20 RID: 10784 RVA: 0x00003A93 File Offset: 0x00001C93
		public PropertyChangedEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002A21 RID: 10785 RVA: 0x000D2F4A File Offset: 0x000D114A
		public static implicit operator PropertyChangedEventHandler(Action<Object, PropertyChangedEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<PropertyChangedEventHandler>(A_0);
		}

		// Token: 0x06002A22 RID: 10786 RVA: 0x000D2F52 File Offset: 0x000D1152
		public static PropertyChangedEventHandler operator +(PropertyChangedEventHandler A_0, PropertyChangedEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<PropertyChangedEventHandler>();
		}

		// Token: 0x06002A23 RID: 10787 RVA: 0x000D2F60 File Offset: 0x000D1160
		public static PropertyChangedEventHandler operator -(PropertyChangedEventHandler A_0, PropertyChangedEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<PropertyChangedEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x04002124 RID: 8484
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04002125 RID: 8485
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_PropertyChangedEventArgs_0;
	}
}
