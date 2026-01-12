using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x020000F8 RID: 248
	public sealed class UnreferencedObjectEventHandler : MulticastDelegate
	{
		// Token: 0x060014FA RID: 5370 RVA: 0x00076A70 File Offset: 0x00074C70
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnreferencedObjectEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnreferencedObjectEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnreferencedObjectEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x00076AE8 File Offset: 0x00074CE8
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, UnreferencedObjectEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnreferencedObjectEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_UnreferencedObjectEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014FC RID: 5372 RVA: 0x00076B5C File Offset: 0x00074D5C
		// Note: this type is marked as 'beforefieldinit'.
		static UnreferencedObjectEventHandler()
		{
			Il2CppClassPointerStore<UnreferencedObjectEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "UnreferencedObjectEventHandler");
			UnreferencedObjectEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnreferencedObjectEventHandler>.NativeClassPtr, 100666353);
			UnreferencedObjectEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_UnreferencedObjectEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnreferencedObjectEventHandler>.NativeClassPtr, 100666354);
		}

		// Token: 0x060014FD RID: 5373 RVA: 0x000116F2 File Offset: 0x0000F8F2
		public UnreferencedObjectEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060014FE RID: 5374 RVA: 0x00076BAA File Offset: 0x00074DAA
		public static implicit operator UnreferencedObjectEventHandler(Action<Object, UnreferencedObjectEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<UnreferencedObjectEventHandler>(A_0);
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x00076BB2 File Offset: 0x00074DB2
		public static UnreferencedObjectEventHandler operator +(UnreferencedObjectEventHandler A_0, UnreferencedObjectEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<UnreferencedObjectEventHandler>();
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x00076BC0 File Offset: 0x00074DC0
		public static UnreferencedObjectEventHandler operator -(UnreferencedObjectEventHandler A_0, UnreferencedObjectEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<UnreferencedObjectEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x040011CB RID: 4555
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040011CC RID: 4556
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_UnreferencedObjectEventArgs_0;
	}
}
