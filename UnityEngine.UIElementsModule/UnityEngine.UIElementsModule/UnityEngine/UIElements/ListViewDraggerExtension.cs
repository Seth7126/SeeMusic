using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001BB RID: 443
	public static class ListViewDraggerExtension : Object
	{
		// Token: 0x06001828 RID: 6184 RVA: 0x000724A8 File Offset: 0x000706A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 648408, RefRangeEnd = 648409, XrefRangeStart = 648388, XrefRangeEnd = 648408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReusableCollectionItem GetRecycledItemFromId(this BaseVerticalCollectionView listView, int id)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listView);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDraggerExtension.NativeMethodInfoPtr_GetRecycledItemFromId_Public_Static_ReusableCollectionItem_BaseVerticalCollectionView_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReusableCollectionItem>(intPtr3) : null;
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x0007251C File Offset: 0x0007071C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 648429, RefRangeEnd = 648433, XrefRangeStart = 648409, XrefRangeEnd = 648429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReusableCollectionItem GetRecycledItemFromIndex(this BaseVerticalCollectionView listView, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listView);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDraggerExtension.NativeMethodInfoPtr_GetRecycledItemFromIndex_Public_Static_ReusableCollectionItem_BaseVerticalCollectionView_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReusableCollectionItem>(intPtr3) : null;
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x00072590 File Offset: 0x00070790
		// Note: this type is marked as 'beforefieldinit'.
		static ListViewDraggerExtension()
		{
			Il2CppClassPointerStore<ListViewDraggerExtension>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ListViewDraggerExtension");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListViewDraggerExtension>.NativeClassPtr);
			ListViewDraggerExtension.NativeMethodInfoPtr_GetRecycledItemFromId_Public_Static_ReusableCollectionItem_BaseVerticalCollectionView_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDraggerExtension>.NativeClassPtr, 100666033);
			ListViewDraggerExtension.NativeMethodInfoPtr_GetRecycledItemFromIndex_Public_Static_ReusableCollectionItem_BaseVerticalCollectionView_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDraggerExtension>.NativeClassPtr, 100666034);
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x000022B4 File Offset: 0x000004B4
		public ListViewDraggerExtension(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001080 RID: 4224
		private static readonly IntPtr NativeMethodInfoPtr_GetRecycledItemFromId_Public_Static_ReusableCollectionItem_BaseVerticalCollectionView_Int32_0;

		// Token: 0x04001081 RID: 4225
		private static readonly IntPtr NativeMethodInfoPtr_GetRecycledItemFromIndex_Public_Static_ReusableCollectionItem_BaseVerticalCollectionView_Int32_0;
	}
}
