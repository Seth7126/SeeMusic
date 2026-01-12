using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppSystem.IO
{
	// Token: 0x02000766 RID: 1894
	public sealed class PinnedBufferMemoryStream : UnmanagedMemoryStream
	{
		// Token: 0x06005CB0 RID: 23728 RVA: 0x001F9718 File Offset: 0x001F7918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367211, XrefRangeEnd = 1367224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PinnedBufferMemoryStream(Il2CppStructArray<byte> array)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PinnedBufferMemoryStream>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PinnedBufferMemoryStream.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005CB1 RID: 23729 RVA: 0x001F977C File Offset: 0x001F797C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367224, XrefRangeEnd = 1367225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Read(Span<byte> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PinnedBufferMemoryStream.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Span_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005CB2 RID: 23730 RVA: 0x001F97E8 File Offset: 0x001F79E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367225, XrefRangeEnd = 1367226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Write(ReadOnlySpan<byte> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PinnedBufferMemoryStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_ReadOnlySpan_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005CB3 RID: 23731 RVA: 0x001F9848 File Offset: 0x001F7A48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PinnedBufferMemoryStream.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005CB4 RID: 23732 RVA: 0x001F988C File Offset: 0x001F7A8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367226, XrefRangeEnd = 1367229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PinnedBufferMemoryStream.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005CB5 RID: 23733 RVA: 0x001F98E0 File Offset: 0x001F7AE0
		// Note: this type is marked as 'beforefieldinit'.
		static PinnedBufferMemoryStream()
		{
			Il2CppClassPointerStore<PinnedBufferMemoryStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "PinnedBufferMemoryStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PinnedBufferMemoryStream>.NativeClassPtr);
			PinnedBufferMemoryStream.NativeFieldInfoPtr__array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PinnedBufferMemoryStream>.NativeClassPtr, "_array");
			PinnedBufferMemoryStream.NativeFieldInfoPtr__pinningHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PinnedBufferMemoryStream>.NativeClassPtr, "_pinningHandle");
			PinnedBufferMemoryStream.NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PinnedBufferMemoryStream>.NativeClassPtr, 100675772);
			PinnedBufferMemoryStream.NativeMethodInfoPtr_Read_Public_Virtual_Int32_Span_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PinnedBufferMemoryStream>.NativeClassPtr, 100675773);
			PinnedBufferMemoryStream.NativeMethodInfoPtr_Write_Public_Virtual_Void_ReadOnlySpan_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PinnedBufferMemoryStream>.NativeClassPtr, 100675774);
			PinnedBufferMemoryStream.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PinnedBufferMemoryStream>.NativeClassPtr, 100675775);
			PinnedBufferMemoryStream.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PinnedBufferMemoryStream>.NativeClassPtr, 100675776);
		}

		// Token: 0x06005CB6 RID: 23734 RVA: 0x001F999C File Offset: 0x001F7B9C
		public PinnedBufferMemoryStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001773 RID: 6003
		// (get) Token: 0x06005CB7 RID: 23735 RVA: 0x001F99A8 File Offset: 0x001F7BA8
		// (set) Token: 0x06005CB8 RID: 23736 RVA: 0x001F99DC File Offset: 0x001F7BDC
		public unsafe Il2CppStructArray<byte> _array
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PinnedBufferMemoryStream.NativeFieldInfoPtr__array);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PinnedBufferMemoryStream.NativeFieldInfoPtr__array), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001774 RID: 6004
		// (get) Token: 0x06005CB9 RID: 23737 RVA: 0x001F9A04 File Offset: 0x001F7C04
		// (set) Token: 0x06005CBA RID: 23738 RVA: 0x001F9A2C File Offset: 0x001F7C2C
		public unsafe GCHandle _pinningHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PinnedBufferMemoryStream.NativeFieldInfoPtr__pinningHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PinnedBufferMemoryStream.NativeFieldInfoPtr__pinningHandle)) = value;
			}
		}

		// Token: 0x04004D83 RID: 19843
		private static readonly IntPtr NativeFieldInfoPtr__array;

		// Token: 0x04004D84 RID: 19844
		private static readonly IntPtr NativeFieldInfoPtr__pinningHandle;

		// Token: 0x04004D85 RID: 19845
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04004D86 RID: 19846
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Int32_Span_1_Byte_0;

		// Token: 0x04004D87 RID: 19847
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Virtual_Void_ReadOnlySpan_1_Byte_0;

		// Token: 0x04004D88 RID: 19848
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04004D89 RID: 19849
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;
	}
}
