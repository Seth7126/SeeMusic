using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000C5 RID: 197
	[Serializable]
	public sealed class AssemblyLoadEventHandler : MulticastDelegate
	{
		// Token: 0x06000865 RID: 2149 RVA: 0x0003294C File Offset: 0x00030B4C
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 20747, RefRangeEnd = 20824, XrefRangeStart = 20747, XrefRangeEnd = 20824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AssemblyLoadEventHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AssemblyLoadEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyLoadEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x000329C4 File Offset: 0x00030BC4
		[CallerCount(0)]
		public unsafe void Invoke(Object sender, AssemblyLoadEventArgs args)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AssemblyLoadEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_AssemblyLoadEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00032A38 File Offset: 0x00030C38
		// Note: this type is marked as 'beforefieldinit'.
		static AssemblyLoadEventHandler()
		{
			Il2CppClassPointerStore<AssemblyLoadEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "AssemblyLoadEventHandler");
			AssemblyLoadEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyLoadEventHandler>.NativeClassPtr, 100664420);
			AssemblyLoadEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_AssemblyLoadEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AssemblyLoadEventHandler>.NativeClassPtr, 100664421);
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00005EF1 File Offset: 0x000040F1
		public AssemblyLoadEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00032A86 File Offset: 0x00030C86
		public static implicit operator AssemblyLoadEventHandler(Action<Object, AssemblyLoadEventArgs> A_0)
		{
			return DelegateSupport.ConvertDelegate<AssemblyLoadEventHandler>(A_0);
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00032A8E File Offset: 0x00030C8E
		public static AssemblyLoadEventHandler operator +(AssemblyLoadEventHandler A_0, AssemblyLoadEventHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<AssemblyLoadEventHandler>();
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00032A9C File Offset: 0x00030C9C
		public static AssemblyLoadEventHandler operator -(AssemblyLoadEventHandler A_0, AssemblyLoadEventHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<AssemblyLoadEventHandler>();
			}
			return delegate2;
		}

		// Token: 0x04000795 RID: 1941
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000796 RID: 1942
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_AssemblyLoadEventArgs_0;
	}
}
