using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002DE RID: 734
	public sealed class PropertyChangingEventHandler : MulticastDelegate
	{
		// Token: 0x06002A29 RID: 10793 RVA: 0x000D3080 File Offset: 0x000D1280
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertyChangingEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PropertyChangingEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyChangingEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A2A RID: 10794 RVA: 0x000D30F8 File Offset: 0x000D12F8
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, PropertyChangingEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyChangingEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_PropertyChangingEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A2B RID: 10795 RVA: 0x000D316C File Offset: 0x000D136C
		// Note: this type is marked as 'beforefieldinit'.
		static PropertyChangingEventHandler()
		{
			Il2CppClassPointerStore<PropertyChangingEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "PropertyChangingEventHandler");
			PropertyChangingEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyChangingEventHandler>.NativeClassPtr, 100668356);
			PropertyChangingEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_PropertyChangingEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyChangingEventHandler>.NativeClassPtr, 100668357);
		}

		// Token: 0x06002A2C RID: 10796 RVA: 0x00003A93 File Offset: 0x00001C93
		public PropertyChangingEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002A2D RID: 10797 RVA: 0x000D31BA File Offset: 0x000D13BA
		public static implicit operator PropertyChangingEventHandler(Action<Object, PropertyChangingEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<PropertyChangingEventHandler>(A_0);
		}

		// Token: 0x06002A2E RID: 10798 RVA: 0x000D31C2 File Offset: 0x000D13C2
		public static PropertyChangingEventHandler operator +(PropertyChangingEventHandler A_0, PropertyChangingEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<PropertyChangingEventHandler>();
		}

		// Token: 0x06002A2F RID: 10799 RVA: 0x000D31D0 File Offset: 0x000D13D0
		public static PropertyChangingEventHandler operator -(PropertyChangingEventHandler A_0, PropertyChangingEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<PropertyChangingEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x04002128 RID: 8488
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04002129 RID: 8489
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_PropertyChangingEventArgs_0;
	}
}
