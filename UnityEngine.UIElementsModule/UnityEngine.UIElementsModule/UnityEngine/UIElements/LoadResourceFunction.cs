using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000059 RID: 89
	public sealed class LoadResourceFunction : MulticastDelegate
	{
		// Token: 0x060003EB RID: 1003 RVA: 0x00013F7C File Offset: 0x0001217C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624042, XrefRangeEnd = 624049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LoadResourceFunction(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LoadResourceFunction>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LoadResourceFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00013FF4 File Offset: 0x000121F4
		[CallerCount(0)]
		public unsafe Object Invoke(string pathName, Type type, float dpiScaling)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pathName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dpiScaling;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LoadResourceFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_String_Type_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0001408C File Offset: 0x0001228C
		// Note: this type is marked as 'beforefieldinit'.
		static LoadResourceFunction()
		{
			Il2CppClassPointerStore<LoadResourceFunction>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "LoadResourceFunction");
			LoadResourceFunction.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LoadResourceFunction>.NativeClassPtr, 100663746);
			LoadResourceFunction.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_String_Type_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LoadResourceFunction>.NativeClassPtr, 100663747);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00002ABA File Offset: 0x00000CBA
		public LoadResourceFunction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x000140DA File Offset: 0x000122DA
		public static implicit operator LoadResourceFunction(Func<string, Type, float, Object> A_0)
		{
			return DelegateSupport.ConvertDelegate<LoadResourceFunction>(A_0);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x000140E2 File Offset: 0x000122E2
		public static LoadResourceFunction operator +(LoadResourceFunction A_0, LoadResourceFunction A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<LoadResourceFunction>();
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x000140F0 File Offset: 0x000122F0
		public static LoadResourceFunction operator -(LoadResourceFunction A_0, LoadResourceFunction A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<LoadResourceFunction>();
			}
			return delegate2;
		}

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040002D9 RID: 729
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_String_Type_Single_0;
	}
}
