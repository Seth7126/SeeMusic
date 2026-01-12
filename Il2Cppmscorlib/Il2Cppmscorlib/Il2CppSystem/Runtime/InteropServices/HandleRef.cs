using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000518 RID: 1304
	public sealed class HandleRef : ValueType
	{
		// Token: 0x0600411E RID: 16670 RVA: 0x00161EAC File Offset: 0x001600AC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1334089, RefRangeEnd = 1334098, XrefRangeStart = 1334088, XrefRangeEnd = 1334089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HandleRef(Object wrapper, IntPtr handle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HandleRef>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(wrapper);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HandleRef.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x0600411F RID: 16671 RVA: 0x00161F28 File Offset: 0x00160128
		public unsafe IntPtr Handle
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HandleRef.NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004120 RID: 16672 RVA: 0x00161F80 File Offset: 0x00160180
		// Note: this type is marked as 'beforefieldinit'.
		static HandleRef()
		{
			Il2CppClassPointerStore<HandleRef>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "HandleRef");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HandleRef>.NativeClassPtr);
			HandleRef.NativeFieldInfoPtr__wrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HandleRef>.NativeClassPtr, "_wrapper");
			HandleRef.NativeFieldInfoPtr__handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HandleRef>.NativeClassPtr, "_handle");
			HandleRef.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HandleRef>.NativeClassPtr, 100671993);
			HandleRef.NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HandleRef>.NativeClassPtr, 100671994);
		}

		// Token: 0x06004121 RID: 16673 RVA: 0x00007B0B File Offset: 0x00005D0B
		public HandleRef(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06004122 RID: 16674 RVA: 0x00162000 File Offset: 0x00160200
		public HandleRef()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HandleRef>.NativeClassPtr))
		{
		}

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x06004123 RID: 16675 RVA: 0x00162014 File Offset: 0x00160214
		// (set) Token: 0x06004124 RID: 16676 RVA: 0x00162048 File Offset: 0x00160248
		public unsafe Object _wrapper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HandleRef.NativeFieldInfoPtr__wrapper);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HandleRef.NativeFieldInfoPtr__wrapper), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06004125 RID: 16677 RVA: 0x00162070 File Offset: 0x00160270
		// (set) Token: 0x06004126 RID: 16678 RVA: 0x00162098 File Offset: 0x00160298
		public unsafe IntPtr _handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HandleRef.NativeFieldInfoPtr__handle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HandleRef.NativeFieldInfoPtr__handle)) = value;
			}
		}

		// Token: 0x04003683 RID: 13955
		private static readonly IntPtr NativeFieldInfoPtr__wrapper;

		// Token: 0x04003684 RID: 13956
		private static readonly IntPtr NativeFieldInfoPtr__handle;

		// Token: 0x04003685 RID: 13957
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04003686 RID: 13958
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0;
	}
}
