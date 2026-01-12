using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x0200001E RID: 30
	public sealed class DataColumnChangeEventHandler : MulticastDelegate
	{
		// Token: 0x060001AE RID: 430 RVA: 0x0000C1D8 File Offset: 0x0000A3D8
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataColumnChangeEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataColumnChangeEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnChangeEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000C250 File Offset: 0x0000A450
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, DataColumnChangeEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumnChangeEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_DataColumnChangeEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000C2C4 File Offset: 0x0000A4C4
		// Note: this type is marked as 'beforefieldinit'.
		static DataColumnChangeEventHandler()
		{
			Il2CppClassPointerStore<DataColumnChangeEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataColumnChangeEventHandler");
			DataColumnChangeEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnChangeEventHandler>.NativeClassPtr, 100663555);
			DataColumnChangeEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_DataColumnChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumnChangeEventHandler>.NativeClassPtr, 100663556);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000C312 File Offset: 0x0000A512
		public DataColumnChangeEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000C31B File Offset: 0x0000A51B
		public static implicit operator DataColumnChangeEventHandler(Action<Object, DataColumnChangeEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<DataColumnChangeEventHandler>(A_0);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000C323 File Offset: 0x0000A523
		public static DataColumnChangeEventHandler operator +(DataColumnChangeEventHandler A_0, DataColumnChangeEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<DataColumnChangeEventHandler>();
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000C331 File Offset: 0x0000A531
		public static DataColumnChangeEventHandler operator -(DataColumnChangeEventHandler A_0, DataColumnChangeEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<DataColumnChangeEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_DataColumnChangeEventArgs_0;
	}
}
