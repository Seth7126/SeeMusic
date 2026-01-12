using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem
{
	// Token: 0x02000141 RID: 321
	public sealed class ResolveEventHandler : MulticastDelegate
	{
		// Token: 0x06001047 RID: 4167 RVA: 0x000623D0 File Offset: 0x000605D0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 871282, RefRangeEnd = 871292, XrefRangeStart = 871282, XrefRangeEnd = 871292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResolveEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResolveEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x00062448 File Offset: 0x00060648
		[CallerCount(0)]
		public unsafe Assembly Invoke(Object sender, ResolveEventArgs args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResolveEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Assembly_Object_ResolveEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr3) : null;
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x000624D0 File Offset: 0x000606D0
		// Note: this type is marked as 'beforefieldinit'.
		static ResolveEventHandler()
		{
			Il2CppClassPointerStore<ResolveEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ResolveEventHandler");
			ResolveEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveEventHandler>.NativeClassPtr, 100665804);
			ResolveEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Assembly_Object_ResolveEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResolveEventHandler>.NativeClassPtr, 100665805);
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x00005EF1 File Offset: 0x000040F1
		public ResolveEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x0006251E File Offset: 0x0006071E
		public static implicit operator ResolveEventHandler(Func<Object, ResolveEventArgs, Assembly> A_0)
		{
			return DelegateSupport.ConvertDelegate<ResolveEventHandler>(A_0);
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x00062526 File Offset: 0x00060726
		public static ResolveEventHandler operator +(ResolveEventHandler A_0, ResolveEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<ResolveEventHandler>();
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x00062534 File Offset: 0x00060734
		public static ResolveEventHandler operator -(ResolveEventHandler A_0, ResolveEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<ResolveEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x04000EDE RID: 3806
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000EDF RID: 3807
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Assembly_Object_ResolveEventArgs_0;
	}
}
