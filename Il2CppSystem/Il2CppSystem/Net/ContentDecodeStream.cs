using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net
{
	// Token: 0x020001E7 RID: 487
	public class ContentDecodeStream : WebReadStream
	{
		// Token: 0x06001BD1 RID: 7121 RVA: 0x0008E0A4 File Offset: 0x0008C2A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 596186, RefRangeEnd = 596187, XrefRangeStart = 596172, XrefRangeEnd = 596186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ContentDecodeStream Create(WebOperation operation, Stream innerStream, ContentDecodeStream.Mode mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerStream);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentDecodeStream.NativeMethodInfoPtr_Create_Public_Static_ContentDecodeStream_WebOperation_Stream_Mode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContentDecodeStream>(intPtr3) : null;
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06001BD2 RID: 7122 RVA: 0x0008E130 File Offset: 0x0008C330
		public unsafe Stream OriginalInnerStream
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentDecodeStream.NativeMethodInfoPtr_get_OriginalInnerStream_Private_get_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x06001BD3 RID: 7123 RVA: 0x0008E188 File Offset: 0x0008C388
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 596150, RefRangeEnd = 596154, XrefRangeStart = 596150, XrefRangeEnd = 596154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContentDecodeStream(WebOperation operation, Stream decodeStream, Stream originalInnerStream)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContentDecodeStream>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(decodeStream);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(originalInnerStream);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContentDecodeStream.NativeMethodInfoPtr__ctor_Private_Void_WebOperation_Stream_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x0008E21C File Offset: 0x0008C41C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<int> ProcessReadAsync(Il2CppStructArray<byte> buffer, int offset, int size, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentDecodeStream.NativeMethodInfoPtr_ProcessReadAsync_Protected_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<int>>(intPtr3) : null;
		}

		// Token: 0x06001BD5 RID: 7125 RVA: 0x0008E2D8 File Offset: 0x0008C4D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 596187, XrefRangeEnd = 596196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task FinishReading(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContentDecodeStream.NativeMethodInfoPtr_FinishReading_Internal_Virtual_Task_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06001BD6 RID: 7126 RVA: 0x0008E358 File Offset: 0x0008C558
		// Note: this type is marked as 'beforefieldinit'.
		static ContentDecodeStream()
		{
			Il2CppClassPointerStore<ContentDecodeStream>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "ContentDecodeStream");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContentDecodeStream>.NativeClassPtr);
			ContentDecodeStream.NativeFieldInfoPtr_field_Private_Stream_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContentDecodeStream>.NativeClassPtr, "<OriginalInnerStream>k__BackingField");
			ContentDecodeStream.NativeMethodInfoPtr_Create_Public_Static_ContentDecodeStream_WebOperation_Stream_Mode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentDecodeStream>.NativeClassPtr, 100666833);
			ContentDecodeStream.NativeMethodInfoPtr_get_OriginalInnerStream_Private_get_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentDecodeStream>.NativeClassPtr, 100666834);
			ContentDecodeStream.NativeMethodInfoPtr__ctor_Private_Void_WebOperation_Stream_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentDecodeStream>.NativeClassPtr, 100666835);
			ContentDecodeStream.NativeMethodInfoPtr_ProcessReadAsync_Protected_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentDecodeStream>.NativeClassPtr, 100666836);
			ContentDecodeStream.NativeMethodInfoPtr_FinishReading_Internal_Virtual_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContentDecodeStream>.NativeClassPtr, 100666837);
		}

		// Token: 0x06001BD7 RID: 7127 RVA: 0x0008DBD0 File Offset: 0x0008BDD0
		public ContentDecodeStream(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06001BD8 RID: 7128 RVA: 0x0008E400 File Offset: 0x0008C600
		// (set) Token: 0x06001BD9 RID: 7129 RVA: 0x0008E434 File Offset: 0x0008C634
		public new unsafe Stream field_Private_Stream_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentDecodeStream.NativeFieldInfoPtr_field_Private_Stream_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContentDecodeStream.NativeFieldInfoPtr_field_Private_Stream_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040016B9 RID: 5817
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Stream_0;

		// Token: 0x040016BA RID: 5818
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ContentDecodeStream_WebOperation_Stream_Mode_0;

		// Token: 0x040016BB RID: 5819
		private static readonly IntPtr NativeMethodInfoPtr_get_OriginalInnerStream_Private_get_Stream_0;

		// Token: 0x040016BC RID: 5820
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_WebOperation_Stream_Stream_0;

		// Token: 0x040016BD RID: 5821
		private static readonly IntPtr NativeMethodInfoPtr_ProcessReadAsync_Protected_Virtual_Task_1_Int32_Il2CppStructArray_1_Byte_Int32_Int32_CancellationToken_0;

		// Token: 0x040016BE RID: 5822
		private static readonly IntPtr NativeMethodInfoPtr_FinishReading_Internal_Virtual_Task_CancellationToken_0;

		// Token: 0x020001E8 RID: 488
		public enum Mode
		{
			// Token: 0x040016C0 RID: 5824
			GZip,
			// Token: 0x040016C1 RID: 5825
			Deflate
		}
	}
}
