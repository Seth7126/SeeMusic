using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000056 RID: 86
	public sealed class HierarchyEvent : MulticastDelegate
	{
		// Token: 0x06000364 RID: 868 RVA: 0x000112AC File Offset: 0x0000F4AC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 623833, RefRangeEnd = 623838, XrefRangeStart = 623821, XrefRangeEnd = 623833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HierarchyEvent(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HierarchyEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HierarchyEvent.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00011324 File Offset: 0x0000F524
		[CallerCount(0)]
		public unsafe void Invoke(VisualElement ve, HierarchyChangeType changeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref changeType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HierarchyEvent.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VisualElement_HierarchyChangeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00011390 File Offset: 0x0000F590
		// Note: this type is marked as 'beforefieldinit'.
		static HierarchyEvent()
		{
			Il2CppClassPointerStore<HierarchyEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "HierarchyEvent");
			HierarchyEvent.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HierarchyEvent>.NativeClassPtr, 100663665);
			HierarchyEvent.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VisualElement_HierarchyChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HierarchyEvent>.NativeClassPtr, 100663666);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00002ABA File Offset: 0x00000CBA
		public HierarchyEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000368 RID: 872 RVA: 0x000113DE File Offset: 0x0000F5DE
		public static implicit operator HierarchyEvent(Action<VisualElement, HierarchyChangeType> A_0)
		{
			return DelegateSupport.ConvertDelegate<HierarchyEvent>(A_0);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x000113E6 File Offset: 0x0000F5E6
		public static HierarchyEvent operator +(HierarchyEvent A_0, HierarchyEvent A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<HierarchyEvent>();
		}

		// Token: 0x0600036A RID: 874 RVA: 0x000113F4 File Offset: 0x0000F5F4
		public static HierarchyEvent operator -(HierarchyEvent A_0, HierarchyEvent A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<HierarchyEvent>();
			}
			return delegate2;
		}

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000277 RID: 631
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VisualElement_HierarchyChangeType_0;
	}
}
