using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Contexts
{
	// Token: 0x02000453 RID: 1107
	public sealed class CrossContextDelegate : MulticastDelegate
	{
		// Token: 0x06003645 RID: 13893 RVA: 0x0012EFC8 File Offset: 0x0012D1C8
		[CallerCount(1182)]
		[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CrossContextDelegate(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CrossContextDelegate>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossContextDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003646 RID: 13894 RVA: 0x0012F040 File Offset: 0x0012D240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Invoke()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CrossContextDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003647 RID: 13895 RVA: 0x0012F084 File Offset: 0x0012D284
		// Note: this type is marked as 'beforefieldinit'.
		static CrossContextDelegate()
		{
			Il2CppClassPointerStore<CrossContextDelegate>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Contexts", "CrossContextDelegate");
			CrossContextDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossContextDelegate>.NativeClassPtr, 100670906);
			CrossContextDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CrossContextDelegate>.NativeClassPtr, 100670907);
		}

		// Token: 0x06003648 RID: 13896 RVA: 0x00005EF1 File Offset: 0x000040F1
		public CrossContextDelegate(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06003649 RID: 13897 RVA: 0x0012F0D2 File Offset: 0x0012D2D2
		public static implicit operator CrossContextDelegate(Action A_0)
		{
			return DelegateSupport.ConvertDelegate<CrossContextDelegate>(A_0);
		}

		// Token: 0x0600364A RID: 13898 RVA: 0x0012F0DA File Offset: 0x0012D2DA
		public static CrossContextDelegate operator +(CrossContextDelegate A_0, CrossContextDelegate A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<CrossContextDelegate>();
		}

		// Token: 0x0600364B RID: 13899 RVA: 0x0012F0E8 File Offset: 0x0012D2E8
		public static CrossContextDelegate operator -(CrossContextDelegate A_0, CrossContextDelegate A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<CrossContextDelegate>();
			}
			return delegate2;
		}

		// Token: 0x04002F1E RID: 12062
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04002F1F RID: 12063
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;
	}
}
