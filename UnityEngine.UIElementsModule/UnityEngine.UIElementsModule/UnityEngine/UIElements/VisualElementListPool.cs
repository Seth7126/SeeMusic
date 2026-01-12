using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020000EA RID: 234
	public static class VisualElementListPool : Object
	{
		// Token: 0x06000B06 RID: 2822 RVA: 0x00038710 File Offset: 0x00036910
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 633615, RefRangeEnd = 633616, XrefRangeStart = 633605, XrefRangeEnd = 633615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<VisualElement> Copy(List<VisualElement> elements)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elements);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementListPool.NativeMethodInfoPtr_Copy_Public_Static_List_1_VisualElement_List_1_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<VisualElement>>(intPtr3) : null;
			}
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x00038770 File Offset: 0x00036970
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 633629, RefRangeEnd = 633634, XrefRangeStart = 633616, XrefRangeEnd = 633629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<VisualElement> Get(int initialCapacity = 0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialCapacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementListPool.NativeMethodInfoPtr_Get_Public_Static_List_1_VisualElement_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<VisualElement>>(intPtr3) : null;
			}
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x000387CC File Offset: 0x000369CC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 633655, RefRangeEnd = 633662, XrefRangeStart = 633634, XrefRangeEnd = 633655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Release(List<VisualElement> elements)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elements);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualElementListPool.NativeMethodInfoPtr_Release_Public_Static_Void_List_1_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x00038818 File Offset: 0x00036A18
		// Note: this type is marked as 'beforefieldinit'.
		static VisualElementListPool()
		{
			Il2CppClassPointerStore<VisualElementListPool>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualElementListPool");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualElementListPool>.NativeClassPtr);
			VisualElementListPool.NativeFieldInfoPtr_pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualElementListPool>.NativeClassPtr, "pool");
			VisualElementListPool.NativeMethodInfoPtr_Copy_Public_Static_List_1_VisualElement_List_1_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementListPool>.NativeClassPtr, 100664672);
			VisualElementListPool.NativeMethodInfoPtr_Get_Public_Static_List_1_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementListPool>.NativeClassPtr, 100664673);
			VisualElementListPool.NativeMethodInfoPtr_Release_Public_Static_Void_List_1_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualElementListPool>.NativeClassPtr, 100664674);
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x000022B4 File Offset: 0x000004B4
		public VisualElementListPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x00038898 File Offset: 0x00036A98
		// (set) Token: 0x06000B0C RID: 2828 RVA: 0x000388C3 File Offset: 0x00036AC3
		public unsafe static ObjectPool<List<VisualElement>> pool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualElementListPool.NativeFieldInfoPtr_pool, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<List<VisualElement>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualElementListPool.NativeFieldInfoPtr_pool, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000817 RID: 2071
		private static readonly IntPtr NativeFieldInfoPtr_pool;

		// Token: 0x04000818 RID: 2072
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Public_Static_List_1_VisualElement_List_1_VisualElement_0;

		// Token: 0x04000819 RID: 2073
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_List_1_VisualElement_Int32_0;

		// Token: 0x0400081A RID: 2074
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Static_Void_List_1_VisualElement_0;
	}
}
