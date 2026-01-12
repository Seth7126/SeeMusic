using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x0200004B RID: 75
	public sealed class DataTableNewRowEventHandler : MulticastDelegate
	{
		// Token: 0x0600071E RID: 1822 RVA: 0x0002BB00 File Offset: 0x00029D00
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTableNewRowEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataTableNewRowEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTableNewRowEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0002BB78 File Offset: 0x00029D78
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, DataTableNewRowEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTableNewRowEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_DataTableNewRowEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0002BBEC File Offset: 0x00029DEC
		// Note: this type is marked as 'beforefieldinit'.
		static DataTableNewRowEventHandler()
		{
			Il2CppClassPointerStore<DataTableNewRowEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataTableNewRowEventHandler");
			DataTableNewRowEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTableNewRowEventHandler>.NativeClassPtr, 100664461);
			DataTableNewRowEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_DataTableNewRowEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTableNewRowEventHandler>.NativeClassPtr, 100664462);
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0000C312 File Offset: 0x0000A512
		public DataTableNewRowEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0002BC3A File Offset: 0x00029E3A
		public static implicit operator DataTableNewRowEventHandler(Action<Object, DataTableNewRowEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<DataTableNewRowEventHandler>(A_0);
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0002BC42 File Offset: 0x00029E42
		public static DataTableNewRowEventHandler operator +(DataTableNewRowEventHandler A_0, DataTableNewRowEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<DataTableNewRowEventHandler>();
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x0002BC50 File Offset: 0x00029E50
		public static DataTableNewRowEventHandler operator -(DataTableNewRowEventHandler A_0, DataTableNewRowEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<DataTableNewRowEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x040005C1 RID: 1473
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040005C2 RID: 1474
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_DataTableNewRowEventArgs_0;
	}
}
