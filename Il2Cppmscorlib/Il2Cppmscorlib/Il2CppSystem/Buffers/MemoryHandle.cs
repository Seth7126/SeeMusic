using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppSystem.Buffers
{
	// Token: 0x0200074C RID: 1868
	public sealed class MemoryHandle : ValueType
	{
		// Token: 0x06005B9B RID: 23451 RVA: 0x001F35E0 File Offset: 0x001F17E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1365713, RefRangeEnd = 1365715, XrefRangeStart = 1365712, XrefRangeEnd = 1365713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MemoryHandle(void* pointer, GCHandle handle = default(GCHandle), IPinnable pinnable = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MemoryHandle>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pointer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handle;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pinnable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryHandle.NativeMethodInfoPtr__ctor_Public_Void_ptr_Void_GCHandle_IPinnable_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001745 RID: 5957
		// (get) Token: 0x06005B9C RID: 23452 RVA: 0x001F3674 File Offset: 0x001F1874
		public unsafe void* Pointer
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryHandle.NativeMethodInfoPtr_get_Pointer_Public_get_ptr_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<void*>(intPtr3) : null;
			}
		}

		// Token: 0x06005B9D RID: 23453 RVA: 0x001F36D0 File Offset: 0x001F18D0
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1365721, RefRangeEnd = 1365730, XrefRangeStart = 1365715, XrefRangeEnd = 1365721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MemoryHandle.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005B9E RID: 23454 RVA: 0x001F3718 File Offset: 0x001F1918
		// Note: this type is marked as 'beforefieldinit'.
		static MemoryHandle()
		{
			Il2CppClassPointerStore<MemoryHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Buffers", "MemoryHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MemoryHandle>.NativeClassPtr);
			MemoryHandle.NativeFieldInfoPtr__pointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemoryHandle>.NativeClassPtr, "_pointer");
			MemoryHandle.NativeFieldInfoPtr__handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemoryHandle>.NativeClassPtr, "_handle");
			MemoryHandle.NativeFieldInfoPtr__pinnable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MemoryHandle>.NativeClassPtr, "_pinnable");
			MemoryHandle.NativeMethodInfoPtr__ctor_Public_Void_ptr_Void_GCHandle_IPinnable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryHandle>.NativeClassPtr, 100675597);
			MemoryHandle.NativeMethodInfoPtr_get_Pointer_Public_get_ptr_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryHandle>.NativeClassPtr, 100675598);
			MemoryHandle.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MemoryHandle>.NativeClassPtr, 100675599);
		}

		// Token: 0x06005B9F RID: 23455 RVA: 0x00007B0B File Offset: 0x00005D0B
		public MemoryHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06005BA0 RID: 23456 RVA: 0x001F37C0 File Offset: 0x001F19C0
		public MemoryHandle()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MemoryHandle>.NativeClassPtr))
		{
		}

		// Token: 0x17001742 RID: 5954
		// (get) Token: 0x06005BA1 RID: 23457 RVA: 0x001F37D4 File Offset: 0x001F19D4
		// (set) Token: 0x06005BA2 RID: 23458 RVA: 0x001F3808 File Offset: 0x001F1A08
		public unsafe void* _pointer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemoryHandle.NativeFieldInfoPtr__pointer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemoryHandle.NativeFieldInfoPtr__pointer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001743 RID: 5955
		// (get) Token: 0x06005BA3 RID: 23459 RVA: 0x001F3830 File Offset: 0x001F1A30
		// (set) Token: 0x06005BA4 RID: 23460 RVA: 0x001F3858 File Offset: 0x001F1A58
		public unsafe GCHandle _handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemoryHandle.NativeFieldInfoPtr__handle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemoryHandle.NativeFieldInfoPtr__handle)) = value;
			}
		}

		// Token: 0x17001744 RID: 5956
		// (get) Token: 0x06005BA5 RID: 23461 RVA: 0x001F387C File Offset: 0x001F1A7C
		// (set) Token: 0x06005BA6 RID: 23462 RVA: 0x001F38B0 File Offset: 0x001F1AB0
		public unsafe IPinnable _pinnable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemoryHandle.NativeFieldInfoPtr__pinnable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPinnable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MemoryHandle.NativeFieldInfoPtr__pinnable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004C96 RID: 19606
		private static readonly IntPtr NativeFieldInfoPtr__pointer;

		// Token: 0x04004C97 RID: 19607
		private static readonly IntPtr NativeFieldInfoPtr__handle;

		// Token: 0x04004C98 RID: 19608
		private static readonly IntPtr NativeFieldInfoPtr__pinnable;

		// Token: 0x04004C99 RID: 19609
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_Void_GCHandle_IPinnable_0;

		// Token: 0x04004C9A RID: 19610
		private static readonly IntPtr NativeMethodInfoPtr_get_Pointer_Public_get_ptr_Void_0;

		// Token: 0x04004C9B RID: 19611
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
	}
}
