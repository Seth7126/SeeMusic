using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Linq
{
	// Token: 0x02000094 RID: 148
	public sealed class Buffer<TElement> : ValueType
	{
		// Token: 0x06000463 RID: 1123 RVA: 0x0001DEC0 File Offset: 0x0001C0C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 850710, RefRangeEnd = 850712, XrefRangeStart = 850669, XrefRangeEnd = 850710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Buffer(IEnumerable<TElement> source)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Buffer<TElement>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Buffer<TElement>.NativeMethodInfoPtr__ctor_Internal_Void_IEnumerable_1_TElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0001DF28 File Offset: 0x0001C128
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 850716, RefRangeEnd = 850718, XrefRangeStart = 850712, XrefRangeEnd = 850716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppArrayBase<TElement> ToArray()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Buffer<TElement>.NativeMethodInfoPtr_ToArray_Internal_Il2CppArrayBase_1_TElement_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return Il2CppArrayBase<TElement>.WrapNativeGenericArrayPointer(intPtr);
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0001DF78 File Offset: 0x0001C178
		// Note: this type is marked as 'beforefieldinit'.
		static Buffer()
		{
			Il2CppClassPointerStore<Buffer<TElement>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq", "Buffer`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TElement>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Buffer<TElement>>.NativeClassPtr);
			Buffer<TElement>.NativeFieldInfoPtr_items = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Buffer<TElement>>.NativeClassPtr, "items");
			Buffer<TElement>.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Buffer<TElement>>.NativeClassPtr, "count");
			Buffer<TElement>.NativeMethodInfoPtr__ctor_Internal_Void_IEnumerable_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Buffer<TElement>>.NativeClassPtr, 100663731);
			Buffer<TElement>.NativeMethodInfoPtr_ToArray_Internal_Il2CppArrayBase_1_TElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Buffer<TElement>>.NativeClassPtr, 100663732);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001C4B6 File Offset: 0x0001A6B6
		public Buffer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0001E033 File Offset: 0x0001C233
		public Buffer()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Buffer<TElement>>.NativeClassPtr))
		{
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0001E048 File Offset: 0x0001C248
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x0001E071 File Offset: 0x0001C271
		public unsafe Il2CppArrayBase<TElement> items
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Buffer<TElement>.NativeFieldInfoPtr_items);
				return Il2CppArrayBase<TElement>.WrapNativeGenericArrayPointer(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Buffer<TElement>.NativeFieldInfoPtr_items), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x0001E098 File Offset: 0x0001C298
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x0001E0C0 File Offset: 0x0001C2C0
		public unsafe int count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Buffer<TElement>.NativeFieldInfoPtr_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Buffer<TElement>.NativeFieldInfoPtr_count)) = value;
			}
		}

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeFieldInfoPtr_items;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeFieldInfoPtr_count;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IEnumerable_1_TElement_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeMethodInfoPtr_ToArray_Internal_Il2CppArrayBase_1_TElement_0;
	}
}
