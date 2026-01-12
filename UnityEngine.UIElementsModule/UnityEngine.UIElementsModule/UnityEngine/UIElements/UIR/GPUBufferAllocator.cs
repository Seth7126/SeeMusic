using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000341 RID: 833
	public class GPUBufferAllocator : Object
	{
		// Token: 0x06002C70 RID: 11376 RVA: 0x000CF70C File Offset: 0x000CD90C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 670148, RefRangeEnd = 670149, XrefRangeStart = 670137, XrefRangeEnd = 670148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GPUBufferAllocator(uint maxSize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GPUBufferAllocator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxSize;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GPUBufferAllocator.NativeMethodInfoPtr__ctor_Public_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x000CF76C File Offset: 0x000CD96C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 670155, RefRangeEnd = 670161, XrefRangeStart = 670149, XrefRangeEnd = 670155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Alloc Allocate(uint size, bool shortLived)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shortLived;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GPUBufferAllocator.NativeMethodInfoPtr_Allocate_Public_Alloc_UInt32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Alloc(intPtr);
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x000CF7DC File Offset: 0x000CD9DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 670162, RefRangeEnd = 670164, XrefRangeStart = 670161, XrefRangeEnd = 670162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Free(Alloc alloc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(alloc));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GPUBufferAllocator.NativeMethodInfoPtr_Free_Public_Void_Alloc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06002C73 RID: 11379 RVA: 0x000CF83C File Offset: 0x000CDA3C
		public unsafe bool isEmpty
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GPUBufferAllocator.NativeMethodInfoPtr_get_isEmpty_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002C74 RID: 11380 RVA: 0x000CF88C File Offset: 0x000CDA8C
		[CallerCount(0)]
		public unsafe bool HighLowCollide()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GPUBufferAllocator.NativeMethodInfoPtr_HighLowCollide_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002C75 RID: 11381 RVA: 0x000CF8DC File Offset: 0x000CDADC
		// Note: this type is marked as 'beforefieldinit'.
		static GPUBufferAllocator()
		{
			Il2CppClassPointerStore<GPUBufferAllocator>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "GPUBufferAllocator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GPUBufferAllocator>.NativeClassPtr);
			GPUBufferAllocator.NativeFieldInfoPtr_m_Low = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GPUBufferAllocator>.NativeClassPtr, "m_Low");
			GPUBufferAllocator.NativeFieldInfoPtr_m_High = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GPUBufferAllocator>.NativeClassPtr, "m_High");
			GPUBufferAllocator.NativeMethodInfoPtr__ctor_Public_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GPUBufferAllocator>.NativeClassPtr, 100668285);
			GPUBufferAllocator.NativeMethodInfoPtr_Allocate_Public_Alloc_UInt32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GPUBufferAllocator>.NativeClassPtr, 100668286);
			GPUBufferAllocator.NativeMethodInfoPtr_Free_Public_Void_Alloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GPUBufferAllocator>.NativeClassPtr, 100668287);
			GPUBufferAllocator.NativeMethodInfoPtr_get_isEmpty_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GPUBufferAllocator>.NativeClassPtr, 100668288);
			GPUBufferAllocator.NativeMethodInfoPtr_HighLowCollide_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GPUBufferAllocator>.NativeClassPtr, 100668289);
		}

		// Token: 0x06002C76 RID: 11382 RVA: 0x000022B4 File Offset: 0x000004B4
		public GPUBufferAllocator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06002C77 RID: 11383 RVA: 0x000CF998 File Offset: 0x000CDB98
		// (set) Token: 0x06002C78 RID: 11384 RVA: 0x000CF9CC File Offset: 0x000CDBCC
		public unsafe BestFitAllocator m_Low
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GPUBufferAllocator.NativeFieldInfoPtr_m_Low);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BestFitAllocator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GPUBufferAllocator.NativeFieldInfoPtr_m_Low), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06002C79 RID: 11385 RVA: 0x000CF9F4 File Offset: 0x000CDBF4
		// (set) Token: 0x06002C7A RID: 11386 RVA: 0x000CFA28 File Offset: 0x000CDC28
		public unsafe BestFitAllocator m_High
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GPUBufferAllocator.NativeFieldInfoPtr_m_High);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BestFitAllocator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GPUBufferAllocator.NativeFieldInfoPtr_m_High), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001EFA RID: 7930
		private static readonly IntPtr NativeFieldInfoPtr_m_Low;

		// Token: 0x04001EFB RID: 7931
		private static readonly IntPtr NativeFieldInfoPtr_m_High;

		// Token: 0x04001EFC RID: 7932
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_0;

		// Token: 0x04001EFD RID: 7933
		private static readonly IntPtr NativeMethodInfoPtr_Allocate_Public_Alloc_UInt32_Boolean_0;

		// Token: 0x04001EFE RID: 7934
		private static readonly IntPtr NativeMethodInfoPtr_Free_Public_Void_Alloc_0;

		// Token: 0x04001EFF RID: 7935
		private static readonly IntPtr NativeMethodInfoPtr_get_isEmpty_Public_get_Boolean_0;

		// Token: 0x04001F00 RID: 7936
		private static readonly IntPtr NativeMethodInfoPtr_HighLowCollide_Private_Boolean_0;
	}
}
