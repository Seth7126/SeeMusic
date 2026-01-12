using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x0200029F RID: 671
	public sealed class CollectionChangeEventHandler : MulticastDelegate
	{
		// Token: 0x06002784 RID: 10116 RVA: 0x000C4B6C File Offset: 0x000C2D6C
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CollectionChangeEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CollectionChangeEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionChangeEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002785 RID: 10117 RVA: 0x000C4BE4 File Offset: 0x000C2DE4
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, CollectionChangeEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionChangeEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_CollectionChangeEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002786 RID: 10118 RVA: 0x000C4C58 File Offset: 0x000C2E58
		// Note: this type is marked as 'beforefieldinit'.
		static CollectionChangeEventHandler()
		{
			Il2CppClassPointerStore<CollectionChangeEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "CollectionChangeEventHandler");
			CollectionChangeEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionChangeEventHandler>.NativeClassPtr, 100667979);
			CollectionChangeEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_CollectionChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionChangeEventHandler>.NativeClassPtr, 100667980);
		}

		// Token: 0x06002787 RID: 10119 RVA: 0x00003A93 File Offset: 0x00001C93
		public CollectionChangeEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x000C4CA6 File Offset: 0x000C2EA6
		public static implicit operator CollectionChangeEventHandler(Action<Object, CollectionChangeEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<CollectionChangeEventHandler>(A_0);
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x000C4CAE File Offset: 0x000C2EAE
		public static CollectionChangeEventHandler operator +(CollectionChangeEventHandler A_0, CollectionChangeEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<CollectionChangeEventHandler>();
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x000C4CBC File Offset: 0x000C2EBC
		public static CollectionChangeEventHandler operator -(CollectionChangeEventHandler A_0, CollectionChangeEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<CollectionChangeEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x04001F5A RID: 8026
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04001F5B RID: 8027
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_CollectionChangeEventArgs_0;
	}
}
