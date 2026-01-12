using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x0200003D RID: 61
	public sealed class DataSetClearEventhandler : MulticastDelegate
	{
		// Token: 0x060004B5 RID: 1205 RVA: 0x0001DFD0 File Offset: 0x0001C1D0
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataSetClearEventhandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataSetClearEventhandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSetClearEventhandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0001E048 File Offset: 0x0001C248
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(table);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataSetClearEventhandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0001E0BC File Offset: 0x0001C2BC
		// Note: this type is marked as 'beforefieldinit'.
		static DataSetClearEventhandler()
		{
			Il2CppClassPointerStore<DataSetClearEventhandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataSetClearEventhandler");
			DataSetClearEventhandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSetClearEventhandler>.NativeClassPtr, 100664109);
			DataSetClearEventhandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataSetClearEventhandler>.NativeClassPtr, 100664110);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0000C312 File Offset: 0x0000A512
		public DataSetClearEventhandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0001E10A File Offset: 0x0001C30A
		public static implicit operator DataSetClearEventhandler(Action<Object, DataTable> A_0)
		{
			return DelegateSupport.ConvertDelegate<DataSetClearEventhandler>(A_0);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0001E112 File Offset: 0x0001C312
		public static DataSetClearEventhandler operator +(DataSetClearEventhandler A_0, DataSetClearEventhandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<DataSetClearEventhandler>();
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0001E120 File Offset: 0x0001C320
		public static DataSetClearEventhandler operator -(DataSetClearEventhandler A_0, DataSetClearEventhandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<DataSetClearEventhandler>();
			}
			return delegate2;
		}

		// Token: 0x040003D8 RID: 984
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040003D9 RID: 985
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_DataTable_0;
	}
}
