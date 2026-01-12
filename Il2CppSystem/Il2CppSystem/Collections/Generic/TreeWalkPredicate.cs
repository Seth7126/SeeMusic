using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Collections.Generic
{
	// Token: 0x02000352 RID: 850
	public sealed class TreeWalkPredicate<T> : MulticastDelegate
	{
		// Token: 0x06003168 RID: 12648 RVA: 0x000FA9AC File Offset: 0x000F8BAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 618864, XrefRangeEnd = 618871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TreeWalkPredicate(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreeWalkPredicate<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeWalkPredicate<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003169 RID: 12649 RVA: 0x000FAA24 File Offset: 0x000F8C24
		[CallerCount(0)]
		public unsafe bool Invoke(SortedSet<T>.Node node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeWalkPredicate<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Node_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600316A RID: 12650 RVA: 0x000FAA8C File Offset: 0x000F8C8C
		// Note: this type is marked as 'beforefieldinit'.
		static TreeWalkPredicate()
		{
			Il2CppClassPointerStore<TreeWalkPredicate<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.dll", "System.Collections.Generic", "TreeWalkPredicate`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			TreeWalkPredicate<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeWalkPredicate<T>>.NativeClassPtr, 100669337);
			TreeWalkPredicate<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Node_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeWalkPredicate<T>>.NativeClassPtr, 100669338);
		}

		// Token: 0x0600316B RID: 12651 RVA: 0x00003A93 File Offset: 0x00001C93
		public TreeWalkPredicate(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600316C RID: 12652 RVA: 0x000FAB15 File Offset: 0x000F8D15
		public static implicit operator TreeWalkPredicate<T>(Func<SortedSet<T>.Node, bool> A_0)
		{
			return DelegateSupport.ConvertDelegate<TreeWalkPredicate<T>>(A_0);
		}

		// Token: 0x0600316D RID: 12653 RVA: 0x000FAB1D File Offset: 0x000F8D1D
		public static TreeWalkPredicate<T>operator +(TreeWalkPredicate<T> A_0, TreeWalkPredicate<T> A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<TreeWalkPredicate<T>>();
		}

		// Token: 0x0600316E RID: 12654 RVA: 0x000FAB2B File Offset: 0x000F8D2B
		public static TreeWalkPredicate<T>operator -(TreeWalkPredicate<T> A_0, TreeWalkPredicate<T> A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<TreeWalkPredicate<T>>();
			}
			return delegate2;
		}

		// Token: 0x04002648 RID: 9800
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04002649 RID: 9801
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Boolean_Node_T_0;
	}
}
