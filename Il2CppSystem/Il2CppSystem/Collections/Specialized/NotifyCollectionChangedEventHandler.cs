using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Collections.Specialized
{
	// Token: 0x02000321 RID: 801
	public sealed class NotifyCollectionChangedEventHandler : MulticastDelegate
	{
		// Token: 0x06002E00 RID: 11776 RVA: 0x000E765C File Offset: 0x000E585C
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NotifyCollectionChangedEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotifyCollectionChangedEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotifyCollectionChangedEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E01 RID: 11777 RVA: 0x000E76D4 File Offset: 0x000E58D4
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, NotifyCollectionChangedEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotifyCollectionChangedEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_NotifyCollectionChangedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E02 RID: 11778 RVA: 0x000E7748 File Offset: 0x000E5948
		// Note: this type is marked as 'beforefieldinit'.
		static NotifyCollectionChangedEventHandler()
		{
			Il2CppClassPointerStore<NotifyCollectionChangedEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Collections.Specialized", "NotifyCollectionChangedEventHandler");
			NotifyCollectionChangedEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotifyCollectionChangedEventHandler>.NativeClassPtr, 100668865);
			NotifyCollectionChangedEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_NotifyCollectionChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotifyCollectionChangedEventHandler>.NativeClassPtr, 100668866);
		}

		// Token: 0x06002E03 RID: 11779 RVA: 0x00003A93 File Offset: 0x00001C93
		public NotifyCollectionChangedEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002E04 RID: 11780 RVA: 0x000E7796 File Offset: 0x000E5996
		public static implicit operator NotifyCollectionChangedEventHandler(Action<Object, NotifyCollectionChangedEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<NotifyCollectionChangedEventHandler>(A_0);
		}

		// Token: 0x06002E05 RID: 11781 RVA: 0x000E779E File Offset: 0x000E599E
		public static NotifyCollectionChangedEventHandler operator +(NotifyCollectionChangedEventHandler A_0, NotifyCollectionChangedEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<NotifyCollectionChangedEventHandler>();
		}

		// Token: 0x06002E06 RID: 11782 RVA: 0x000E77AC File Offset: 0x000E59AC
		public static NotifyCollectionChangedEventHandler operator -(NotifyCollectionChangedEventHandler A_0, NotifyCollectionChangedEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<NotifyCollectionChangedEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x040023D7 RID: 9175
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040023D8 RID: 9176
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_NotifyCollectionChangedEventArgs_0;
	}
}
