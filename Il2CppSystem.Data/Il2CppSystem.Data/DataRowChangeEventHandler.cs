using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x02000039 RID: 57
	public sealed class DataRowChangeEventHandler : MulticastDelegate
	{
		// Token: 0x0600048B RID: 1163 RVA: 0x0001D34C File Offset: 0x0001B54C
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRowChangeEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataRowChangeEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowChangeEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0001D3C4 File Offset: 0x0001B5C4
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, DataRowChangeEventArgs e)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataRowChangeEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_DataRowChangeEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0001D438 File Offset: 0x0001B638
		// Note: this type is marked as 'beforefieldinit'.
		static DataRowChangeEventHandler()
		{
			Il2CppClassPointerStore<DataRowChangeEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataRowChangeEventHandler");
			DataRowChangeEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowChangeEventHandler>.NativeClassPtr, 100664088);
			DataRowChangeEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_DataRowChangeEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataRowChangeEventHandler>.NativeClassPtr, 100664089);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0000C312 File Offset: 0x0000A512
		public DataRowChangeEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0001D486 File Offset: 0x0001B686
		public static implicit operator DataRowChangeEventHandler(Action<Object, DataRowChangeEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<DataRowChangeEventHandler>(A_0);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0001D48E File Offset: 0x0001B68E
		public static DataRowChangeEventHandler operator +(DataRowChangeEventHandler A_0, DataRowChangeEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<DataRowChangeEventHandler>();
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0001D49C File Offset: 0x0001B69C
		public static DataRowChangeEventHandler operator -(DataRowChangeEventHandler A_0, DataRowChangeEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<DataRowChangeEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_DataRowChangeEventArgs_0;
	}
}
