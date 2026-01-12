using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000555 RID: 1365
	public class DefaultExecutionOrder : Attribute
	{
		// Token: 0x06001C79 RID: 7289 RVA: 0x00059DE4 File Offset: 0x00057FE4
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultExecutionOrder(int order)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultExecutionOrder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref order;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultExecutionOrder.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06001C7A RID: 7290 RVA: 0x00059E44 File Offset: 0x00058044
		public unsafe int order
		{
			[CallerCount(37)]
			[CachedScanResults(RefRangeStart = 659993, RefRangeEnd = 660030, XrefRangeStart = 659993, XrefRangeEnd = 660030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultExecutionOrder.NativeMethodInfoPtr_get_order_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x00059E94 File Offset: 0x00058094
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultExecutionOrder()
		{
			Il2CppClassPointerStore<DefaultExecutionOrder>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "DefaultExecutionOrder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultExecutionOrder>.NativeClassPtr);
			DefaultExecutionOrder.NativeFieldInfoPtr_m_Order = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultExecutionOrder>.NativeClassPtr, "m_Order");
			DefaultExecutionOrder.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultExecutionOrder>.NativeClassPtr, 100665336);
			DefaultExecutionOrder.NativeMethodInfoPtr_get_order_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultExecutionOrder>.NativeClassPtr, 100665337);
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x000020D4 File Offset: 0x000002D4
		public DefaultExecutionOrder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06001C7D RID: 7293 RVA: 0x00059F00 File Offset: 0x00058100
		// (set) Token: 0x06001C7E RID: 7294 RVA: 0x00059F28 File Offset: 0x00058128
		public unsafe int m_Order
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultExecutionOrder.NativeFieldInfoPtr_m_Order);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultExecutionOrder.NativeFieldInfoPtr_m_Order)) = value;
			}
		}

		// Token: 0x040011D5 RID: 4565
		private static readonly IntPtr NativeFieldInfoPtr_m_Order;

		// Token: 0x040011D6 RID: 4566
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x040011D7 RID: 4567
		private static readonly IntPtr NativeMethodInfoPtr_get_order_Public_get_Int32_0;
	}
}
