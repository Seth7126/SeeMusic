using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000048 RID: 72
	public sealed class DataTableClearEventHandler : MulticastDelegate
	{
		// Token: 0x060006E1 RID: 1761 RVA: 0x0002A5AC File Offset: 0x000287AC
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataTableClearEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataTableClearEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTableClearEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0002A624 File Offset: 0x00028824
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, DataTableClearEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataTableClearEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_DataTableClearEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0002A698 File Offset: 0x00028898
		// Note: this type is marked as 'beforefieldinit'.
		static DataTableClearEventHandler()
		{
			Il2CppClassPointerStore<DataTableClearEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataTableClearEventHandler");
			DataTableClearEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTableClearEventHandler>.NativeClassPtr, 100664427);
			DataTableClearEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_DataTableClearEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataTableClearEventHandler>.NativeClassPtr, 100664428);
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0000C312 File Offset: 0x0000A512
		public DataTableClearEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0002A6E6 File Offset: 0x000288E6
		public static implicit operator DataTableClearEventHandler(Action<Object, DataTableClearEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<DataTableClearEventHandler>(A_0);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0002A6EE File Offset: 0x000288EE
		public static DataTableClearEventHandler operator +(DataTableClearEventHandler A_0, DataTableClearEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<DataTableClearEventHandler>();
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0002A6FC File Offset: 0x000288FC
		public static DataTableClearEventHandler operator -(DataTableClearEventHandler A_0, DataTableClearEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<DataTableClearEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x04000596 RID: 1430
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000597 RID: 1431
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_DataTableClearEventArgs_0;
	}
}
